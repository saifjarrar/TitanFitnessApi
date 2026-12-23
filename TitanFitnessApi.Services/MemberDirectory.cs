using TitanFitnessApi.Entities.Common;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Members;
using TitanFitnessApi.Models.Members;
using TitanFitnessApi.Models.Memberships;

namespace TitanFitnessApi.Services;

public sealed class MemberDirectory(AppDBContext db, TimeProvider clock)
{
    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public async Task<PagedResult<MemberItem>> ListAsync(DirectoryQuery query, CancellationToken token)
    {
        var day = Today;
        var states = Membership.States(db, day);
        if (query.Search?.Trim() is { Length: > 0 } term)
            states = states.Where(m => m.Member.Name.Contains(term) || m.Member.Id.Contains(term)
                || m.Member.Email.Contains(term));
        if (!string.IsNullOrEmpty(query.Branch))
            states = states.Where(m => m.Member.Branch == query.Branch);
        if (!string.IsNullOrEmpty(query.Status))
        {
            if (!Enum.TryParse<MemberStatus>(query.Status, out var status) || !Enum.IsDefined(status))
                throw new PortalException("Select a valid member status.");
            states = states.Where(m => m.Status == status);
        }

        var total = await states.CountAsync(token);
        var ids = await states.OrderBy(m => m.Member.Name).ThenBy(m => m.Member.Id)
            .Skip(query.Offset).Take(query.PageSize).Select(m => m.Member.Id).ToListAsync(token);
        if (ids.Count == 0) return new([], total);

        var records = await Membership.Query(db, day, ids: ids).AsNoTracking().ToListAsync(token);
        var visits = await db.Members.Where(m => ids.Contains(m.Id))
            .Select(m => new
            {
                m.Id,
                Last = db.CheckIns.Where(v => v.MemberId == m.Id)
                    .OrderByDescending(v => v.Date).ThenByDescending(v => v.Time)
                    .Select(v => new { v.Date, v.Time }).FirstOrDefault()
            }).ToDictionaryAsync(m => m.Id, m => m.Last, token);
        var items = records.OrderBy(m => ids.IndexOf(m.Member.Id)).Select(m =>
        {
            var visit = visits.GetValueOrDefault(m.Member.Id);
            return ToItem(m, day) with
            {
                LastVisitDate = visit is null ? null : DateOnly.FromDateTime(visit.Date),
                LastVisitTime = visit?.Time
            };
        }).ToList();
        return new(items, total);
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
