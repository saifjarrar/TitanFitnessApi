using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Members;
using TitanFitnessApi.Models.Members;
using TitanFitnessApi.Models.Memberships;

namespace TitanFitnessApi.Services;

public sealed class FreezeService(AppDBContext db, TimeProvider clock)
{
    public async Task ScheduleAsync(string memberId, FreezeInput input, CancellationToken token)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var current = await Membership.FindAsync(db, memberId, today, token);
        var period = current.PlanPeriod;
        if (period is null || current.StatusOn(today) != MemberStatus.Active || current.Freeze is not null)
            throw new PortalException("This membership is inactive or already has a freeze.");

        var member = current.Member;
        if (member.FreezesUsed >= period.Plan.MaxFreezes || input.Days < 1 || input.Days > period.Plan.MaxFreezeDays)
            throw new PortalException("This freeze exceeds the plan allowance.");
        if (input.StartDate < today || input.StartDate > DateOnly.FromDateTime(period.EndDate))
            throw new PortalException("Choose a start date within the membership.");

        db.MembershipFreezes.Add(new MembershipFreeze
        {
            SubscriptionId = period.Id,
            StartDate = input.StartDate,
            Days = input.Days,
            Reason = input.Reason.Trim(),
            Notes = input.Notes.Trim()
        });
        member.FreezesUsed++;
        period.EndDate = period.EndDate.AddDays(input.Days);
        await db.SaveChangesAsync(token);
    }
}
