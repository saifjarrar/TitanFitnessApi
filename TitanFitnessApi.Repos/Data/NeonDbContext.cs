using Microsoft.EntityFrameworkCore;

namespace TitanFitnessApi.Data;

public sealed class NeonDbContext(DbContextOptions<NeonDbContext> options) : AppDBContext(options)
{
    public const string Schema = "titan_fitness";

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema(Schema);
        base.OnModelCreating(model);

        // These values represent gym calendar dates, independent of the database time zone.
        model.Entity<Models.CheckIns.CheckIn>().Property(x => x.Date).HasColumnType("date");
        model.Entity<Models.Classes.FitnessClass>().Property(x => x.Date).HasColumnType("date");
        model.Entity<Models.Members.Member>().Property(x => x.JoinedDate).HasColumnType("date");
        model.Entity<Models.Memberships.Subscription>().Property(x => x.EndDate).HasColumnType("date");
    }
}
