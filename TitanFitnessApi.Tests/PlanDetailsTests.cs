using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Plans;
using TitanFitnessApi.Services;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class PlanDetailsTests
{
    [Fact]
    public async Task RejectsFractionsOfACentWithoutSaving()
    {
        await using var db = new AppDBContext(new DbContextOptionsBuilder<AppDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var service = new PlanDetailsService(db);
        var input = new PlanInput("Annual", 20.005m, 12, true, 5, 2, 1, "All Branches");

        await Assert.ThrowsAsync<PortalException>(() => service.SaveAsync(null, input, default));
        Assert.Empty(db.Plans);
    }
}
