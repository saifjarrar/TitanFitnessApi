using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.Common;
using TitanFitnessApi.Entities.DTOs.Classes;
using TitanFitnessApi.Entities.DTOs.CheckIns;
using TitanFitnessApi.Models.Classes;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Services;

public sealed class DashboardService(AppDBContext db, TimeProvider clock, ClassSchedule classes)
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
        var membershipSummary = await Membership.States(db, today).GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Active = g.Count(m => m.Status == MemberStatus.Active),
                Frozen = g.Count(m => m.Status == MemberStatus.Frozen),
                Expired = g.Count(m => m.Status == MemberStatus.Expired),
                Expiring = g.Count(m => m.Status != MemberStatus.Expired && m.EndDate < start.AddDays(7))
            }).SingleOrDefaultAsync(token);
        var total = membershipSummary?.Total ?? 0;
        var active = membershipSummary?.Active ?? 0;
        var frozen = membershipSummary?.Frozen ?? 0;
        var expired = membershipSummary?.Expired ?? 0;
        var expiring = membershipSummary?.Expiring ?? 0;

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
        var rows = await db.CheckIns.AsNoTracking()
            .OrderByDescending(v => v.Date).ThenByDescending(v => v.Time).ThenByDescending(v => v.Id)
            .Skip((page - 1) * 10).Take(10)
            .Select(v => new
            {
                v.Id,
                v.MemberId,
                MemberName = v.Member.Name,
                v.Date,
                v.Time,
                v.Branch,
                v.Notes,
                PlanName = db.Subscriptions.Where(p => p.MemberId == v.MemberId)
                    .OrderByDescending(p => p.EndDate).ThenByDescending(p => p.Id)
                    .Select(p => p.Plan.Name).FirstOrDefault()
            })
            .ToListAsync(token);
        var items = rows.Select(v => new RecentVisit(
            new Visit(v.Id, v.MemberId, v.MemberName, DateOnly.FromDateTime(v.Date),
                v.Time.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture), v.Branch, v.Notes),
            v.PlanName)).ToList();
        return new(items, total);
    }
}
