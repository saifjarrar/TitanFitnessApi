using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Classes;
using TitanFitnessApi.Models.Classes;

namespace TitanFitnessApi.Services;

public sealed class ClassSchedule(AppDBContext db, TimeProvider clock)
{
    public sealed record SchedulePage(List<ClassItem> Items, int Total, int Bookings, int Capacity,
        List<string> Branches);

    public async Task<SchedulePage> ListAsync(string? branch, DateOnly? date, int page,
        int pageSize, bool booking, CancellationToken token)
    {
        var sessions = db.FitnessClasses.AsNoTracking();
        var branches = await sessions.Select(x => x.Branch).Distinct().OrderBy(x => x).ToListAsync(token);
        if (!string.IsNullOrEmpty(branch)) sessions = sessions.Where(x => x.Branch == branch);
        if (date.HasValue)
        {
            var start = date.Value.ToDateTime(TimeOnly.MinValue);
            sessions = sessions.Where(x => x.Date >= start && x.Date < start.AddDays(1));
        }
        var totals = await sessions.GroupBy(x => 1)
            .Select(g => new { Count = g.Count(), Bookings = g.Sum(x => x.Enrolled), Capacity = g.Sum(x => x.Capacity) })
            .SingleOrDefaultAsync(token);
        var now = clock.GetLocalNow().DateTime;
        var today = now.Date;
        var time = TimeOnly.FromDateTime(now);
        var rows = await sessions.Include(x => x.Instructor)
            .OrderByDescending(x => booking && (x.Date > today || x.Date == today && x.StartTime > time)
                && x.Enrolled < x.Capacity && x.Status != FitnessClassStatus.Cancelled && x.Status != FitnessClassStatus.Completed)
            .ThenBy(x => x.Date).ThenBy(x => x.StartTime).ThenBy(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(token);
        return new(rows.Select(ToItem).ToList(), totals?.Count ?? 0, totals?.Bookings ?? 0,
            totals?.Capacity ?? 0, branches);
    }

    internal async Task<FitnessClass> FindAsync(string id, CancellationToken token) =>
        await db.FitnessClasses.Include(s => s.Instructor).SingleOrDefaultAsync(s => s.Id == id, token)
            ?? throw PortalException.NotFound("Class");

    internal ClassItem ToItem(FitnessClass session)
    {
        var date = DateOnly.FromDateTime(session.Date);
        var start = date.ToDateTime(session.StartTime);
        var now = clock.GetLocalNow().DateTime;
        var status = session.Status switch
        {
            FitnessClassStatus.Cancelled or FitnessClassStatus.Completed => session.Status,
            _ when start.AddMinutes(session.Duration) <= now => FitnessClassStatus.Completed,
            _ when start <= now => FitnessClassStatus.Active,
            _ when session.Enrolled >= session.Capacity => FitnessClassStatus.Full,
            _ => FitnessClassStatus.Upcoming
        };
        return new ClassItem(session.Id, session.Name, session.Branch, session.TrainerId,
            session.Instructor?.Name ?? session.Trainer, session.Studio, date,
            session.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture), session.Capacity,
            session.Duration, status.ToString(), session.Description, session.Enrolled, session.Waitlist);
    }
}
