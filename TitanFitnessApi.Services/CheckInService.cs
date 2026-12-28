using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.CheckIns;
using TitanFitnessApi.Models.CheckIns;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Services;

public sealed class CheckInService(AppDBContext db, TimeProvider clock)
{
    public async Task<List<Visit>> ListAsync(string? memberId, int page, int pageSize, CancellationToken token)
    {
        var visits = db.CheckIns.AsNoTracking();
        if (!string.IsNullOrEmpty(memberId))
            visits = visits.Where(v => v.MemberId == memberId);
        var rows = await visits.OrderByDescending(v => v.Date).ThenByDescending(v => v.Time)
            .ThenByDescending(v => v.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(v => new { Visit = v, MemberName = v.Member.Name })
            .ToListAsync(token);
        return rows.Select(row => ToVisit(row.Visit, row.MemberName)).ToList();
    }

    public async Task<Visit> CreateAsync(VisitInput input, CancellationToken token)
    {
        var ammanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");
        var now = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), ammanTimeZone).DateTime;
        var today = DateOnly.FromDateTime(now);
        var time = TimeOnly.ParseExact(input.Time, "HH:mm", CultureInfo.InvariantCulture);
        if (input.Date.ToDateTime(time) > now)
            throw new PortalException("A visit cannot be in the future.");

        var membership = await Membership.FindAsync(db, input.MemberId, input.Date, token);
        var member = membership.Member;
        if (membership.StatusOn(today) != MemberStatus.Active ||
            membership.StatusOn(input.Date) != MemberStatus.Active ||
            input.Date < DateOnly.FromDateTime(member.JoinedDate))
            throw new PortalException("Choose a date covered by an active membership.");
        if (membership.PlanPeriod?.Plan.AccessScope == "Downtown Only" && input.Branch != "Downtown Branch")
            throw new PortalException("This plan only allows visits downtown.");

        var visit = new CheckIn
        {
            Id = RecordId.New("v"),
            MemberId = member.Id,
            Date = input.Date.ToDateTime(TimeOnly.MinValue),
            Time = time,
            Branch = input.Branch,
            Notes = input.Notes.Trim()
        };
        db.CheckIns.Add(visit);
        await db.SaveChangesAsync(token);
        return ToVisit(visit, member.Name);
    }

    private static Visit ToVisit(CheckIn visit, string name) => new(visit.Id, visit.MemberId, name,
        DateOnly.FromDateTime(visit.Date), visit.Time.ToString("HH:mm", CultureInfo.InvariantCulture),
        visit.Branch, visit.Notes);
}
