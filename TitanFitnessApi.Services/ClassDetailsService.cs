using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Classes;
using TitanFitnessApi.Models.Classes;

namespace TitanFitnessApi.Services;

public sealed class ClassDetailsService(AppDBContext db, ClassSchedule schedule, TimeProvider clock)
{
    public async Task<ClassItem> GetAsync(string id, CancellationToken token) =>
        schedule.ToItem(await schedule.FindAsync(id, token));

    public async Task<ClassItem> SaveAsync(string? id, ClassInput input, CancellationToken token)
    {
        var session = id is null ? new FitnessClass { Id = RecordId.New("c") } : await schedule.FindAsync(id, token);
        var trainer = await db.Trainers.SingleOrDefaultAsync(t => t.Id == input.TrainerId, token);
        if (trainer is null || (!trainer.IsActive && trainer.Id != session.TrainerId))
            throw new PortalException("Choose an active trainer.");
        if (input.Capacity < session.Enrolled)
            throw new PortalException("Capacity cannot be lower than current enrollment.");

        var time = TimeOnly.ParseExact(input.StartTime, "HH:mm", CultureInfo.InvariantCulture);
        var start = input.Date.ToDateTime(time);
        if ((id is null || start != session.Date.Add(session.StartTime.ToTimeSpan())) &&
            start <= clock.GetLocalNow().DateTime)
            throw new PortalException("Choose a future start time.");

        if (id is null) db.FitnessClasses.Add(session);
        session.Name = input.Name.Trim();
        session.Branch = input.Branch;
        session.Trainer = trainer.Name;
        session.Instructor = trainer;
        session.Studio = input.Studio.Trim();
        session.Date = input.Date.ToDateTime(TimeOnly.MinValue);
        session.StartTime = time;
        session.Capacity = input.Capacity;
        session.Duration = input.Duration;
        session.Description = input.Description.Trim();
        if (session.Status is FitnessClassStatus.Upcoming or FitnessClassStatus.Full)
            session.Status = session.Enrolled >= input.Capacity ? FitnessClassStatus.Full : FitnessClassStatus.Upcoming;
        await db.SaveChangesAsync(token);
        return schedule.ToItem(session);
    }
}
