using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Classes;
using TitanFitnessApi.Models.Classes;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Services;

public sealed class BookingService(AppDBContext db, ClassSchedule schedule, TimeProvider clock)
{
    public Task<List<string>> MemberIdsAsync(string id, CancellationToken token) =>
        db.ClassBookings.Where(b => b.FitnessClassId == id).Select(b => b.MemberId).ToListAsync(token);

    public async Task<ClassItem> BookAsync(string id, string memberId, CancellationToken token)
    {
        var session = await schedule.FindAsync(id, token);
        if (schedule.ToItem(session).Status != nameof(FitnessClassStatus.Upcoming))
            throw new PortalException("Booking is closed or the class is full.");

        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var day = DateOnly.FromDateTime(session.Date);
        var membership = await Membership.FindAsync(db, memberId, today, token);
        if (membership.StatusOn(today) != MemberStatus.Active || membership.StatusOn(day) != MemberStatus.Active)
            throw new PortalException("Choose a membership active now and on the class date.");
        if (membership.PlanPeriod?.Plan.AccessScope == "Downtown Only" && session.Branch != "Downtown Branch")
            throw new PortalException("This membership only allows classes downtown.");
        if (await db.ClassBookings.AnyAsync(b => b.FitnessClassId == id && b.MemberId == memberId, token))
            throw new PortalException("This member is already booked.");

        // EF checks the original enrollment and capacity in the same transaction as the booking.
        db.ClassBookings.Add(new ClassBooking { FitnessClassId = session.Id, MemberId = membership.Member.Id });
        session.Enrolled++;
        if (session.Enrolled == session.Capacity) session.Status = FitnessClassStatus.Full;
        await db.SaveChangesAsync(token);
        return schedule.ToItem(session);
    }
}
