using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Models.Members;
using Xunit;

namespace TitanFitnessApi.Tests;

public class PersistenceTests
{
    [Fact]
    public void SqlServerModelMatchesLatestMigration()
    {
        var options = new DbContextOptionsBuilder<AppDBContext>()
            .UseSqlServer("Server=localhost;Database=SchemaCheck;Integrated Security=true")
            .Options;
        using var context = new AppDBContext(options);

        Assert.Contains("20261130122537_AddGymEntities", context.Database.GetMigrations());
        Assert.False(context.Database.HasPendingModelChanges());
        Assert.NotEqual(typeof(Member).Assembly, typeof(AppDBContext).Assembly);
    }
}
