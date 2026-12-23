using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.DTOs.Plans;
using TitanFitnessApi.Models.Memberships;

namespace TitanFitnessApi.Services;

public sealed class PlanDetailsService(AppDBContext db)
{
    public async Task<PlanListItem> GetAsync(string id, CancellationToken token) =>
        ToItem(await FindAsync(id, token));

    public async Task<PlanListItem> SaveAsync(string? id, PlanInput input, CancellationToken token)
    {
        if (decimal.Round(input.Price, 2) != input.Price)
            throw new PortalException("Use at most two decimal places for the price.");

        var plan = id is null ? new Plan { Id = RecordId.New("p") } : await FindAsync(id, token);
        if (id is null) db.Plans.Add(plan);
        plan.Name = input.Name.Trim();
        plan.Price = input.Price;
        plan.DurationMonths = input.DurationMonths;
        plan.IsPublished = input.IsPublished;
        plan.AccessScope = input.AccessScope;
        plan.MaxFreezeDays = input.MaxFreezeDays;
        plan.MaxFreezes = input.MaxFreezes;
        plan.GuestPassQuota = input.GuestPassQuota;
        await db.SaveChangesAsync(token);
        return ToItem(plan);
    }

    private async Task<Plan> FindAsync(string id, CancellationToken token) =>
        await db.Plans.SingleOrDefaultAsync(p => p.Id == id, token) ?? throw PortalException.NotFound("Plan");

    private static PlanListItem ToItem(Plan plan) => new(plan.Id, plan.Name, plan.Price,
        plan.DurationMonths, plan.IsPublished, plan.MaxFreezeDays, plan.MaxFreezes,
        plan.GuestPassQuota, plan.AccessScope);
}
