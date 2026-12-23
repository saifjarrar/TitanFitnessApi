using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Services;

namespace TitanFitnessApi.Access;

public sealed class ManagerAccounts(AppDBContext db, IConfiguration config, UserManager<IdentityUser> users)
{
    public const string DisabledClaim = "titan_disabled";
    public const string OwnerPolicy = "AccountOwner";

    public static bool IsOwner(IConfiguration config, string? email) =>
        !string.IsNullOrWhiteSpace(email) &&
        string.Equals(config["Portal:InitialManagerEmail"]?.Trim(), email, StringComparison.OrdinalIgnoreCase);

    public sealed record Account(string Id, string Email, bool IsOwner, bool Verified, bool Disabled);

    private IQueryable<IdentityUser> Managers() =>
        db.Users.Where(u => db.UserClaims.Any(c => c.UserId == u.Id && c.ClaimValue == "manager" &&
            (c.ClaimType == "portal" || c.ClaimType == "invitation")));

    public async Task<List<Account>> ListAsync(CancellationToken token)
    {
        var rows = await Managers().AsNoTracking().OrderBy(u => u.Email)
            .Select(u => new
            {
                u.Id, u.Email, u.EmailConfirmed,
                Disabled = db.UserClaims.Any(c => c.UserId == u.Id && c.ClaimType == DisabledClaim)
            }).ToListAsync(token);
        return rows.Select(u => new Account(u.Id, u.Email!, IsOwner(config, u.Email), u.EmailConfirmed, u.Disabled))
            .OrderByDescending(u => u.IsOwner).ToList();
    }

    public async Task SetDisabledAsync(string id, bool disabled, ClaimsPrincipal actor, CancellationToken token)
    {
        var account = await Managers().SingleOrDefaultAsync(u => u.Id == id, token)
            ?? throw PortalException.NotFound("Manager");
        if (users.GetUserId(actor) == account.Id || IsOwner(config, account.Email))
            throw new PortalException("The owner account cannot be disabled.");

        var marker = await db.UserClaims.SingleOrDefaultAsync(
            c => c.UserId == id && c.ClaimType == DisabledClaim, token);
        if (disabled == (marker is not null)) return;

        if (disabled)
            db.UserClaims.Add(new IdentityUserClaim<string> { UserId = id, ClaimType = DisabledClaim, ClaimValue = "true" });
        else
            db.UserClaims.Remove(marker!);

        // Invalidate existing cookies and verification codes together with the access change.
        var challenge = await db.UserTokens.FindAsync([id, ManagerAccess.Provider, ManagerAccess.Key], token);
        if (challenge is not null) db.UserTokens.Remove(challenge);
        var result = await users.UpdateSecurityStampAsync(account);
        if (!result.Succeeded)
            throw new PortalException("The account changed. Refresh and try again.");
    }
}
