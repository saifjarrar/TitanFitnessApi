using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Models.CheckIns;
using TitanFitnessApi.Models.Classes;
using TitanFitnessApi.Models.Members;
using TitanFitnessApi.Models.Memberships;
using TitanFitnessApi.Models.Trainers;

namespace TitanFitnessApi.Data;

public class AppDBContext : IdentityDbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options)
        : base(options)
    {
    }

    protected AppDBContext(DbContextOptions options) : base(options) { }

    public DbSet<Member> Members { get; set; } = null!;

    public DbSet<Plan> Plans { get; set; } = null!;

    public DbSet<Subscription> Subscriptions { get; set; } = null!;

    public DbSet<Trainer> Trainers { get; set; } = null!;

    public DbSet<FitnessClass> FitnessClasses { get; set; } = null!;

    public DbSet<CheckIn> CheckIns { get; set; } = null!;

    public DbSet<MembershipFreeze> MembershipFreezes => Set<MembershipFreeze>();

    public DbSet<ClassBooking> ClassBookings => Set<ClassBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var bookings = modelBuilder.Entity<ClassBooking>();
        bookings.HasKey(b => new { b.FitnessClassId, b.MemberId });
        bookings.HasOne(b => b.Session).WithMany().HasForeignKey(b => b.FitnessClassId)
            .OnDelete(DeleteBehavior.Restrict);
        bookings.HasOne(b => b.Member).WithMany().HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        var sessions = modelBuilder.Entity<FitnessClass>();
        sessions.HasOne(c => c.Instructor).WithMany().HasForeignKey(c => c.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);
        sessions.Property(c => c.Enrolled).IsConcurrencyToken();
        sessions.Property(c => c.Capacity).IsConcurrencyToken();
        sessions.Property(c => c.Date).IsConcurrencyToken();
        sessions.Property(c => c.StartTime).IsConcurrencyToken();
        sessions.Property(c => c.Status).IsConcurrencyToken();

        modelBuilder.Entity<CheckIn>()
            .HasIndex(visit => new { visit.MemberId, visit.Date, visit.Time })
            .IsUnique();

        modelBuilder.Entity<Subscription>().Property(s => s.EndDate).IsConcurrencyToken();

        modelBuilder.Entity<Subscription>()
            .HasOne(subscription => subscription.Member)
            .WithMany(member => member.Subscriptions)
            .HasForeignKey(subscription => subscription.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Subscription>()
            .HasOne(subscription => subscription.Plan)
            .WithMany(plan => plan.Subscriptions)
            .HasForeignKey(subscription => subscription.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CheckIn>()
            .HasOne(checkIn => checkIn.Member)
            .WithMany(member => member.CheckIns)
            .HasForeignKey(checkIn => checkIn.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Plan>()
            .Property(plan => plan.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Subscription>()
            .Property(subscription => subscription.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Member>()
            .HasIndex(member => member.Email)
            .IsUnique();

        modelBuilder.Entity<Trainer>()
            .HasIndex(trainer => trainer.Email)
            .IsUnique();

        modelBuilder.Entity<Member>()
            .Property(member => member.FreezesUsed)
            .HasDefaultValue(0);

        modelBuilder.Entity<Member>()
            .Property(member => member.GuestPassesUsed)
            .HasDefaultValue(0);

        modelBuilder.Entity<FitnessClass>()
            .Property(fitnessClass => fitnessClass.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
