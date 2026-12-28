using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TitanFitnessApi.Access;
using TitanFitnessApi.Data;
using TitanFitnessApi.Services;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class ManagerInvitationTests
{
    private const string Email = "new-manager@example.invalid";

    [Fact]
    public async Task FailedDeliveryAllowsImmediateInvitationRetryAsync()
    {
        var mail = new TestMail { Fail = true };
        await using var provider = CreateServices(mail);
        await using var scope = provider.CreateAsyncScope();
        var access = scope.ServiceProvider.GetRequiredService<ManagerAccess>();

        await Assert.ThrowsAsync<MailUnavailableException>(() => access.RequestAsync(Email, true, default));
        mail.Fail = false;
        await access.RequestAsync(Email, true, default);

        Assert.Equal(Email, mail.Recipient);
        await Assert.ThrowsAsync<PortalException>(() => access.RequestAsync(Email, true, default));
        Assert.Equal(1, mail.Sent);
    }

    [Fact]
    public async Task OnlyOwnerInvitationReportsIneligibleAccountAsync()
    {
        var mail = new TestMail();
        await using var provider = CreateServices(mail);
        await using var scope = provider.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var access = scope.ServiceProvider.GetRequiredService<ManagerAccess>();
        var result = await users.CreateAsync(new IdentityUser { UserName = Email, Email = Email });
        Assert.True(result.Succeeded);

        await Assert.ThrowsAsync<PortalException>(() => access.RequestAsync(Email, true, default));
        await access.RequestAsync(Email, false, default);
        Assert.Equal(0, mail.Sent);
    }

    private static ServiceProvider CreateServices(IVerificationMail mail)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDBContext>(options => options
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        services.AddIdentityCore<IdentityUser>().AddEntityFrameworkStores<AppDBContext>();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(mail);
        services.AddScoped<ManagerAccess>();
        return services.BuildServiceProvider(validateScopes: true);
    }

    private sealed class TestMail : IVerificationMail
    {
        public bool Fail { get; set; }
        public string? Recipient { get; private set; }
        public int Sent { get; private set; }

        public Task SendAsync(string recipient, string code, bool activation, CancellationToken token)
        {
            Assert.True(activation);
            Assert.Matches("^[0-9]{6}$", code);
            if (Fail)
            {
                throw new MailUnavailableException();
            }

            Recipient = recipient;
            Sent++;
            return Task.CompletedTask;
        }
    }
}
