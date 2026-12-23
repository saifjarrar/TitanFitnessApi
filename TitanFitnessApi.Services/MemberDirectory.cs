using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Members;
using TitanFitnessApi.Models.Members;
using TitanFitnessApi.Models.Memberships;

namespace TitanFitnessApi.Services;

public sealed class MemberDirectory(AppDBContext db, TimeProvider clock)
{
    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public async Task<List<MemberItem>> ListAsync(CancellationToken token)
    {
        var day = Today;
        var memberships = await Membership.Query(db, day).AsNoTracking().ToListAsync(token);
        return memberships.OrderBy(m => m.Member.Name).ThenBy(m => m.Member.Id)
            .Select(m => ToItem(m, day)).ToList();
    }

    public async Task<MemberItem> RegisterAsync(Registration input, CancellationToken token)
    {
        var plan = await db.Plans.SingleOrDefaultAsync(p => p.Id == input.PlanId && p.IsPublished, token);
        if (plan is null || (plan.AccessScope != "All Branches" && input.Branch != "Downtown Branch"))
            throw new PortalException("Select a published plan for this branch.");

        var email = input.Email.Trim().ToLowerInvariant();
        if (await db.Members.AnyAsync(m => m.Email == email, token))
            throw new PortalException("This member email is already registered.");

        var today = Today;
        var member = new Member
        {
            Id = RecordId.New("TF-"),
            Name = input.Name.Trim(),
            Email = email,
            Branch = input.Branch,
            JoinedDate = today.ToDateTime(TimeOnly.MinValue),
            Status = MemberStatus.Active
        };
        var period = new Subscription
        {
            Member = member,
            Plan = plan,
            Price = plan.Price,
            EndDate = member.JoinedDate.AddMonths(plan.DurationMonths)
        };
        db.Subscriptions.Add(period);
        await db.SaveChangesAsync(token);
        return ToItem(new Membership(member, period, null), today);
    }

    internal static MemberItem ToItem(Membership current, DateOnly day)
    {
        var (member, period, freeze) = current;
        var plan = period?.Plan;
        return new MemberItem(member.Id, member.Name, member.Email, member.Phone, member.Address,
            member.Branch, current.StatusOn(day).ToString(), DateOnly.FromDateTime(member.JoinedDate),
            plan?.Id, plan?.Name ?? "", period?.Price ?? 0,
            period is null ? null : DateOnly.FromDateTime(period.EndDate),
            plan?.MaxFreezes ?? 0, plan?.MaxFreezeDays ?? 0, member.FreezesUsed,
            plan?.GuestPassQuota ?? 0, member.GuestPassesUsed,
            freeze is null ? null : new FreezeInput(freeze.StartDate, freeze.Days, freeze.Reason, freeze.Notes));
    }
}
