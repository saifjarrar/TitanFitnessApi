using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.CheckIns;
using TitanFitnessApi.Services;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class CheckInTests
{
    [Fact]
    public async Task RejectsFutureVisitsBeforeWriting()
    {
        await using var db = new AppDBContext(new DbContextOptionsBuilder<AppDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var visits = new CheckInService(db, TimeProvider.System);
        var ammanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");
        var tomorrowInAmman = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, ammanTimeZone).DateTime.AddDays(1);
        var input = new VisitInput("m", DateOnly.FromDateTime(tomorrowInAmman),
            "12:00", "Downtown Branch", "");
        var error = await Assert.ThrowsAsync<PortalException>(() => visits.CreateAsync(input, default));
        Assert.Contains("future", error.Message);
        Assert.Empty(db.CheckIns);
    }
}
