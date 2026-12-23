using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Members;

namespace TitanFitnessApi.Services;

public sealed class MemberProfileService(AppDBContext db, TimeProvider clock)
{
    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public async Task<MemberItem> GetAsync(string id, CancellationToken token) =>
        MemberDirectory.ToItem(await Membership.FindAsync(db, id, Today, token), Today);

    public async Task<MemberItem> UpdateAsync(string id, MemberContact input, CancellationToken token)
    {
        var day = Today;
        var current = await Membership.FindAsync(db, id, day, token);
        var member = current.Member;
        var email = input.Email.Trim().ToLowerInvariant();
        if (await db.Members.AnyAsync(m => m.Id != id && m.Email == email, token))
            throw new PortalException("Another member uses this email.");
        if (current.PlanPeriod?.Plan.AccessScope == "Downtown Only" && input.Branch != "Downtown Branch")
            throw new PortalException("The current plan only allows the downtown branch.");

        member.Name = input.Name.Trim();
        member.Email = email;
        member.Phone = input.Phone.Trim();
        member.Address = input.Address.Trim();
        member.Branch = input.Branch;
        await db.SaveChangesAsync(token);
        return MemberDirectory.ToItem(current, day);
    }
}
