using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Members;
using TitanFitnessApi.Models.Memberships;
using TitanFitnessApi.Services;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class MemberDirectoryTests
{
    [Fact]
    public async Task RegistrationUsesPublishedPlanPriceAndRejectsDuplicateEmail()
    {
        await using var db = new AppDBContext(new DbContextOptionsBuilder<AppDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var plan = new Plan
        {
            Id = "p", Name = "Monthly", AccessScope = "All Branches", Price = 50, DurationMonths = 1
        };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();
        var service = new MemberDirectory(db, TimeProvider.System);
        var input = new Registration("Test", "Test@example.invalid", "Downtown Branch", plan.Id);

        await Assert.ThrowsAsync<PortalException>(() => service.RegisterAsync(input, default));
        plan.IsPublished = true;
        await db.SaveChangesAsync();
        var result = await service.RegisterAsync(input, default);
        Assert.Equal(plan.Price, result.PlanPrice);
        Assert.Equal(result.JoinedDate.AddMonths(1), result.PlanEndDate);
        await Assert.ThrowsAsync<PortalException>(() =>
            service.RegisterAsync(input with { Email = "test@example.invalid" }, default));
        Assert.Single(db.Members);
        Assert.Single(db.Subscriptions);
    }
}
