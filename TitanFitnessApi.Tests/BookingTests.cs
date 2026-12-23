using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Models.Classes;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class BookingTests
{
    [Fact]
    public async Task ConcurrentUpdatesCannotBothClaimTheLastSeat()
    {
        var options = new DbContextOptionsBuilder<AppDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var first = new AppDBContext(options);
        await using var second = new AppDBContext(options);
        first.FitnessClasses.Add(new FitnessClass { Id = "last", Capacity = 1 });
        await first.SaveChangesAsync();
        var a = await first.FitnessClasses.SingleAsync();
        var b = await second.FitnessClasses.SingleAsync();
        a.Enrolled++;
        b.Enrolled++;
        await first.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
        Assert.Equal(1, await first.FitnessClasses.Select(c => c.Enrolled).SingleAsync());
    }
}
