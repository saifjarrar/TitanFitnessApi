using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Models.Members;

namespace TitanFitnessApi.Services;

public sealed class WorkspaceService(AppDBContext db, TimeProvider clock)
{
    public sealed record Link(string Label, string Detail, string[] LinkPath);
    public sealed record Option(string Id, string Name);

    public async Task<List<Link>> SearchAsync(string? search, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(search)) return [];
        var term = search.Trim();
        var matches = db.Members.Select(x => new { x.Name, x.Id, Kind = "Member", Path = "/members" })
            .Concat(db.FitnessClasses.Select(x => new { x.Name, x.Id, Kind = "Class", Path = "/classes" }))
            .Concat(db.Trainers.Select(x => new { x.Name, x.Id, Kind = "Trainer", Path = "/trainers" }))
            .Concat(db.Plans.Select(x => new { x.Name, x.Id, Kind = "Plan", Path = "/plans" }));
        var rows = await matches.Where(x => x.Name.Contains(term) || x.Id.Contains(term))
            .OrderByDescending(x => x.Id == term || x.Name == term)
            .ThenByDescending(x => x.Name.StartsWith(term)).ThenBy(x => x.Name).ThenBy(x => x.Kind)
            .ThenBy(x => x.Id).Take(7).ToListAsync(token);
        return rows.Select(x => new Link(x.Name, x.Kind + " · " + x.Id, [x.Path, x.Id])).ToList();
    }

    public async Task<List<Link>> RemindersAsync(CancellationToken token)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var expired = await Membership.States(db, today).Where(x => x.Status == MemberStatus.Expired)
            .OrderBy(x => x.Member.Name).ThenBy(x => x.Member.Id).Take(10)
            .Select(x => new { x.Member.Name, x.Member.Id }).ToListAsync(token);
        var waiting = await db.FitnessClasses.Where(x => x.Waitlist > 0)
            .OrderBy(x => x.Date).ThenBy(x => x.Id).Take(10)
            .Select(x => new { x.Name, x.Id, x.Waitlist }).ToListAsync(token);
        return expired.Select(x => new Link(x.Name, "Membership expired", ["/members", x.Id]))
            .Concat(waiting.Select(x => new Link(x.Name, x.Waitlist + " on the waitlist", ["/classes", x.Id])))
            .ToList();
    }

    public Task<List<Option>> ActiveMembersAsync(string? search, CancellationToken token)
    {
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var active = Membership.States(db, today).Where(x => x.Status == MemberStatus.Active);
        var term = search?.Trim() ?? "";
        if (term.Length > 0)
            active = active.Where(x => x.Member.Id.Contains(term) || x.Member.Name.Contains(term));
        return active.OrderByDescending(x => x.Member.Id == term).ThenBy(x => x.Member.Name)
            .ThenBy(x => x.Member.Id).Take(30).Select(x => new Option(x.Member.Id, x.Member.Name)).ToListAsync(token);
    }

    public sealed record TrainerOption(string Id, string Name, string Specialty, string Branch, bool IsActive);

    public Task<List<TrainerOption>> TrainersAsync(CancellationToken token) =>
        db.Trainers.OrderBy(t => t.Name).ThenBy(t => t.Id)
            .Select(t => new TrainerOption(t.Id, t.Name, t.Specialty, t.Branch, t.IsActive)).ToListAsync(token);

    public Task<List<PlanOption>> PlansAsync(CancellationToken token) =>
        db.Plans.Where(p => p.IsPublished).OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new PlanOption(p.Id, p.Name, p.Price, p.DurationMonths, p.AccessScope)).ToListAsync(token);

    public sealed record PlanOption(string Id, string Name, decimal Price, int DurationMonths, string AccessScope);
}
