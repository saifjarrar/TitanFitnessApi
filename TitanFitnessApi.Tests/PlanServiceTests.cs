using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Plans;
using TitanFitnessApi.Models.Memberships;
using TitanFitnessApi.Services;
using Xunit;

namespace TitanFitnessApi.Tests;

public class PlanServiceTests
{
    private static AppDBContext CreateContext() => new(
        new DbContextOptionsBuilder<AppDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task ListFiltersBeforePagingAndKeepsTotalForEmptyPages()
    {
        await using var context = CreateContext();
        context.Plans.AddRange(
            new Plan { Id = "b", Name = "Pro", IsPublished = true },
            new Plan { Id = "a", Name = "Pro", IsPublished = true },
            new Plan { Id = "c", Name = "Pro", IsPublished = false },
            new Plan { Id = "d", Name = "Basic", IsPublished = true });
        await context.SaveChangesAsync();
        var service = new PlanService(context);
        var query = new PlanListQuery(Search: " Pro ", IsPublished: true, Page: 2, PageSize: 1);

        var page = await service.ListAsync(query);
        Assert.Equal(2, page.Total);
        Assert.Equal("b", Assert.Single(page.Items).Id);

        var empty = await service.ListAsync(query with { Page = int.MaxValue });
        Assert.Empty(empty.Items);
        Assert.Equal(2, empty.Total);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(1, 0)]
    public async Task ListRejectsInvalidPagination(int page, int pageSize)
    {
        await using var context = CreateContext();
        var service = new PlanService(context);
        var query = new PlanListQuery(Page: page, PageSize: pageSize);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.ListAsync(query));
    }
}
