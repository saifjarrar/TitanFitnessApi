using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.Common;
using TitanFitnessApi.Entities.DTOs.Classes;
using TitanFitnessApi.Entities.DTOs.CheckIns;
using TitanFitnessApi.Models.Classes;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Services;

public sealed class DashboardService(AppDBContext db, TimeProvider clock, ClassSchedule classes, CheckInService visits)
{
    public sealed record Attendance(DateOnly Date, int Count, int Prior);
    public sealed record RecentVisit(Visit Visit, string? PlanName);
    public sealed record Overview(DateOnly Today, int Members, int Active, int Frozen, int Expired, int Expiring,
        int CheckIns, int ClassCount, int Bookings, int OpenSpots, int? Occupancy,
        List<ClassItem> Sessions, List<Attendance> Attendance, PagedResult<RecentVisit> Recent);

    public async Task<Overview> GetAsync(int days, CancellationToken token)
    {
        if (days is not (7 or 14 or 30)) throw new PortalException("Choose 7, 14 or 30 days.");
        var start = clock.GetLocalNow().Date;
        var today = DateOnly.FromDateTime(start);
        var states = Membership.States(db, today);
        var stateCounts = await states.GroupBy(m => m.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count, token);
        var total = stateCounts.Values.Sum();
        var active = stateCounts.GetValueOrDefault(MemberStatus.Active);
        var frozen = stateCounts.GetValueOrDefault(MemberStatus.Frozen);
        var expired = stateCounts.GetValueOrDefault(MemberStatus.Expired);
        var expiring = await states.CountAsync(m => m.Status != MemberStatus.Expired &&
            m.EndDate < start.AddDays(7), token);

        var counts = await db.CheckIns.Where(v => v.Date >= start.AddDays(1 - 2 * days) && v.Date < start.AddDays(1))
            .GroupBy(v => v.Date.Date).Select(g => new { Day = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Day, x => x.Count, token);
        var attendance = Enumerable.Range(1 - days, days).Select(offset =>
            new Attendance(today.AddDays(offset), counts.GetValueOrDefault(start.AddDays(offset)),
                counts.GetValueOrDefault(start.AddDays(offset - days)))).ToList();

        var sessions = db.FitnessClasses.Where(x => x.Date >= start && x.Date < start.AddDays(1)
            && x.Status != FitnessClassStatus.Cancelled);
        var summary = await sessions.GroupBy(x => 1)
            .Select(g => new { Count = g.Count(), Capacity = g.Sum(x => x.Capacity), Booked = g.Sum(x => x.Enrolled) })
            .SingleOrDefaultAsync(token);
        var capacity = summary?.Capacity ?? 0;
        var booked = summary?.Booked ?? 0;
        var rows = await sessions.AsNoTracking().Include(x => x.Instructor)
            .OrderBy(x => x.StartTime).ThenBy(x => x.Id).Take(4).ToListAsync(token);

        return new(today, total, active, frozen, expired, expiring, counts.GetValueOrDefault(start),
            summary?.Count ?? 0, booked, capacity - booked, capacity == 0 ? null : (int)Math.Round(100d * booked / capacity),
            rows.Select(classes.ToItem).ToList(), attendance,
            await RecentAsync(1, token));
    }

    public async Task<PagedResult<RecentVisit>> RecentAsync(int page, CancellationToken token)
    {
        var total = await db.CheckIns.CountAsync(token);
        var latest = await visits.ListAsync(null, page, 10, token);
        var ids = latest.Select(v => v.MemberId).Distinct().ToList();
        var plans = await db.Members.Where(m => ids.Contains(m.Id))
            .Select(m => new { m.Id, Name = db.Subscriptions.Where(p => p.MemberId == m.Id)
                .OrderByDescending(p => p.EndDate).ThenByDescending(p => p.Id).Select(p => p.Plan.Name).FirstOrDefault() })
            .ToDictionaryAsync(m => m.Id, m => m.Name, token);
        var items = latest.Select(v => new RecentVisit(v, plans.GetValueOrDefault(v.MemberId))).ToList();
        return new(items, total);
    }
}
