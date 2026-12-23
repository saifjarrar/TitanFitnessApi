using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.Common;
using TitanFitnessApi.Entities.DTOs.CheckIns;
using TitanFitnessApi.Entities.DTOs.Members;
using TitanFitnessApi.Models.Memberships;
using TitanFitnessApi.Services;
using Xunit;

namespace TitanFitnessApi.Tests;

public sealed class PortalReadTests
{
    [Fact]
    public async Task DirectoryAndDashboardRespectFiltersAndPageBoundaries()
    {
        var name = "TitanReadTest" + Guid.NewGuid().ToString("N");
        var options = new DbContextOptionsBuilder<AppDBContext>();
        if (Environment.GetEnvironmentVariable("TITAN_TEST_SQL") == "1")
            options.UseSqlServer($"Server=.;Database={name};Integrated Security=true;TrustServerCertificate=true");
        else
            options.UseInMemoryDatabase(name);
        await using var db = new AppDBContext(options.Options);
        await db.Database.EnsureCreatedAsync();
        try
        {
            var clock = TimeProvider.System;
            var directory = new MemberDirectory(db, clock);
            db.Plans.Add(new Plan { Id = "p", Name = "Monthly", AccessScope = "All Branches",
                Price = 50, DurationMonths = 1, IsPublished = true });
            await db.SaveChangesAsync();
            foreach (var user in new[] { "Ann", "Anna", "Ben" })
                await directory.RegisterAsync(new Registration(user, user + "@example.invalid", "Downtown Branch", "p"), default);

            var page = await directory.ListAsync(new DirectoryQuery
                { Search = "Ann", Status = "Active", Branch = "Downtown Branch", PageSize = 1, Page = 2 }, default);
            Assert.Equal(2, page.Total);
            Assert.Equal("Anna", Assert.Single(page.Items).Name);
            var workspace = new WorkspaceService(db, clock);
            Assert.Equal(2, (await workspace.SearchAsync("Ann", default)).Count);
            Assert.Empty(await workspace.RemindersAsync(default));
            Assert.Equal(3, (await workspace.ActiveMembersAsync(null, default)).Count);
            var classes = new ClassSchedule(db, clock);
            Assert.Empty((await classes.ListAsync(null, null, 1, 10, true, default)).Items);
            var visits = new CheckInService(db, clock);
            var today = DateOnly.FromDateTime(clock.GetLocalNow().Date);
            var id = page.Items.Single().Id;
            await visits.CreateAsync(new VisitInput(id, today, "00:00", "Downtown Branch", ""), default);
            var visited = await directory.ListAsync(new DirectoryQuery { Search = id }, default);
            Assert.Equal(today, Assert.Single(visited.Items).LastVisitDate);
            Assert.Empty(await visits.ListAsync(id, 2, 1, default));
            var dashboard = new DashboardService(db, clock, classes, visits);
            var data = await dashboard.GetAsync(30, default);
            Assert.Equal(3, data.Active);
            Assert.Equal(30, data.Attendance.Count);
            Assert.Equal(1, data.Attendance.Last().Count);
            Assert.Equal("Monthly", Assert.Single(data.Recent.Items).PlanName);
            Assert.Empty((await new TrainerDirectory(db).ListAsync(
                new DirectoryQuery { Status = "Active", Search = "Anna" }, default)).Items);
            Assert.Null(data.Occupancy);
            await Assert.ThrowsAsync<PortalException>(() => dashboard.GetAsync(8, default));
        }
        finally
        {
            await db.Database.EnsureDeletedAsync();
        }
    }
}
