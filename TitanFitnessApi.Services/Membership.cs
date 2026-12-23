using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Models.Members;
using TitanFitnessApi.Models.Memberships;

namespace TitanFitnessApi.Services;

// Derive scheduled freezes on the gym's calendar without relying on a midnight job.
internal sealed record Membership(Member Member, Subscription? PlanPeriod, MembershipFreeze? Freeze)
{
    public MemberStatus StatusOn(DateOnly day)
    {
        if (Member.Status == MemberStatus.Expired || PlanPeriod is null ||
            DateOnly.FromDateTime(PlanPeriod.EndDate) < day)
            return MemberStatus.Expired;
        if (Member.Status == MemberStatus.Frozen || (Freeze is not null &&
            Freeze.StartDate <= day && day < Freeze.StartDate.AddDays(Freeze.Days)))
            return MemberStatus.Frozen;
        return MemberStatus.Active;
    }

    // Keep the status expression translatable so filtering happens before pagination.
    public static IQueryable<MemberState> States(AppDBContext db, DateOnly day)
    {
        var start = day.ToDateTime(TimeOnly.MinValue);
        return from member in db.Members.AsNoTracking()
               from period in db.Subscriptions.Where(p => p.MemberId == member.Id)
                   .OrderByDescending(p => p.EndDate).ThenByDescending(p => p.Id).Take(1).DefaultIfEmpty()
               select new MemberState
               {
                   Member = member,
                   EndDate = period == null ? null : period.EndDate,
                   Status = member.Status == MemberStatus.Expired || period == null || period.EndDate < start
                       ? MemberStatus.Expired
                       : member.Status == MemberStatus.Frozen || db.MembershipFreezes.Any(f =>
                           f.SubscriptionId == period.Id && f.StartDate <= day && f.StartDate.AddDays(f.Days) > day)
                           ? MemberStatus.Frozen : MemberStatus.Active
               };
    }

    internal sealed class MemberState
    {
        public required Member Member { get; init; }
        public DateTime? EndDate { get; init; }
        public MemberStatus Status { get; init; }
    }

    public static IQueryable<Membership> Query(
        AppDBContext db, DateOnly day, string? id = null, List<string>? ids = null) =>
        from member in (ids is null
            ? db.Members.Where(m => id == null || m.Id == id)
            : db.Members.Where(m => ids.Contains(m.Id)))
        from period in db.Subscriptions.Include(s => s.Plan)
            .Where(s => s.MemberId == member.Id)
            .OrderByDescending(s => s.EndDate).ThenByDescending(s => s.Id).Take(1).DefaultIfEmpty()
        from freeze in db.MembershipFreezes
            .Where(f => f.SubscriptionId == period.Id && f.StartDate.AddDays(f.Days) > day)
            .OrderBy(f => f.StartDate).Take(1).DefaultIfEmpty()
        select new Membership(member, period, freeze);

    public static async Task<Membership> FindAsync(
        AppDBContext db, string id, DateOnly day, CancellationToken token) =>
        await Query(db, day, id).SingleOrDefaultAsync(token)
            ?? throw PortalException.NotFound("Member");
}
