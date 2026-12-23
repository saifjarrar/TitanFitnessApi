using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Classes;
using TitanFitnessApi.Models.Classes;

namespace TitanFitnessApi.Services;

public sealed class ClassSchedule(AppDBContext db, TimeProvider clock)
{
    public async Task<List<ClassItem>> ListAsync(CancellationToken token)
    {
        var sessions = await db.FitnessClasses.AsNoTracking().Include(s => s.Instructor)
            .OrderBy(s => s.Date).ThenBy(s => s.StartTime).ToListAsync(token);
        return sessions.Select(ToItem).ToList();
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
