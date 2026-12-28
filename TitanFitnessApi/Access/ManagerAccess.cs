using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Services;

namespace TitanFitnessApi.Access;

public sealed class ManagerAccess(
    AppDBContext db, UserManager<IdentityUser> users, IPasswordHasher<IdentityUser> hasher,
    IVerificationMail mail, IConfiguration config, TimeProvider clock)
{
    internal const string Provider = "TitanFitness";
    internal const string Key = "ManagerVerification";
    private sealed record Challenge(string Hash, DateTimeOffset Sent, int Attempts, bool Activation);

    public async Task RequestAsync(string email, bool invitation, CancellationToken token)
    {
        email = email.Trim();
        var user = await users.FindByEmailAsync(email);
        if (user is not null && await IsDisabledAsync(user))
        {
            if (invitation) throw new PortalException("Enable the account before sending an invitation.");
            return;
        }
        if (user is null)
        {
            var first = string.Equals(email, config["Portal:InitialManagerEmail"], StringComparison.OrdinalIgnoreCase)
                && !await db.Users.AnyAsync(token);
            if (!first && !invitation) return;

            // Pending invitations have no password, confirmed address or access claim.
            user = new IdentityUser { Email = email, UserName = email };
            await using var invitationTransaction = await db.Database.BeginTransactionAsync(token);
            Ensure(await users.CreateAsync(user));
            Ensure(await users.AddClaimAsync(user, new Claim("invitation", "manager")));
            await invitationTransaction.CommitAsync(token);
        }
        else if (user.EmailConfirmed)
        {
            if (invitation) throw new PortalException("This address already has an account.");
            if (!(await users.GetClaimsAsync(user)).Any(c => c.Type == "portal" && c.Value == "manager"))
                return;
        }
        else if (await users.HasPasswordAsync(user) ||
            !(await users.GetClaimsAsync(user)).Any(c => c.Type == "invitation" && c.Value == "manager"))
        {
            if (invitation)
            {
                throw new PortalException("This account is not eligible for a manager invitation. Check its status.");
            }

            return;
        }

        var previous = await ReadAsync(user);
        var now = clock.GetUtcNow();
        if (previous is not null && previous.Sent.AddMinutes(1) > now)
        {
            if (invitation) throw new PortalException("Please wait a minute before sending another invitation.");
            return;
        }

        var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");
        var challenge = new Challenge(hasher.HashPassword(user, code), now, 0, !user.EmailConfirmed);
        await StoreAsync(user, challenge);
        try
        {
            await mail.SendAsync(user.Email!, code, challenge.Activation, token);
        }
        catch (MailUnavailableException)
        {
            Ensure(await users.RemoveAuthenticationTokenAsync(user, Provider, Key));
            throw;
        }
    }

    public async Task ConfirmAsync(string email, string code, string password, CancellationToken token)
    {
        var user = await users.FindByEmailAsync(email.Trim()) ?? throw InvalidCode();
        if (await IsDisabledAsync(user)) throw InvalidCode();
        var challenge = await ReadAsync(user);
        if (challenge is null || challenge.Attempts >= 5 || challenge.Sent.AddMinutes(10) <= clock.GetUtcNow()
            || challenge.Activation == user.EmailConfirmed)
            throw InvalidCode();

        if (hasher.VerifyHashedPassword(user, challenge.Hash, code) == PasswordVerificationResult.Failed)
        {
            await StoreAsync(user, challenge with { Attempts = challenge.Attempts + 1 });
            throw InvalidCode();
        }

        await using var transaction = await db.Database.BeginTransactionAsync(token);
        Ensure(await users.RemoveAuthenticationTokenAsync(user, Provider, Key));
        if (challenge.Activation)
        {
            Ensure(await users.RemoveClaimAsync(user, new Claim("invitation", "manager")));
            user.EmailConfirmed = true;
            Ensure(await users.AddPasswordAsync(user, password));
            Ensure(await users.AddClaimAsync(user, new Claim("portal", "manager")));
        }
        else
        {
            var reset = await users.GeneratePasswordResetTokenAsync(user);
            Ensure(await users.ResetPasswordAsync(user, reset, password));
        }
        await transaction.CommitAsync(token);
    }

    private async Task<bool> IsDisabledAsync(IdentityUser user) =>
        (await users.GetClaimsAsync(user)).Any(c => c.Type == ManagerAccounts.DisabledClaim);

    private async Task<Challenge?> ReadAsync(IdentityUser user)
    {
        var value = await users.GetAuthenticationTokenAsync(user, Provider, Key);
        return value is null ? null : JsonSerializer.Deserialize<Challenge>(value);
    }

    private async Task StoreAsync(IdentityUser user, Challenge challenge) =>
        Ensure(await users.SetAuthenticationTokenAsync(user, Provider, Key, JsonSerializer.Serialize(challenge)));

    private static PortalException InvalidCode() => new("Invalid or expired code. Request a new code if needed.");

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new PortalException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
