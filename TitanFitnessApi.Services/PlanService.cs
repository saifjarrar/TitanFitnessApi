using Microsoft.EntityFrameworkCore;
using TitanFitnessApi.Data;
using TitanFitnessApi.Entities.Common;
using TitanFitnessApi.Entities.DTOs.Plans;
using TitanFitnessApi.Services.Interfaces;

namespace TitanFitnessApi.Services;

public sealed class PlanService(AppDBContext context) : IPlanService
{
    public async Task<PagedResult<PlanListItem>> ListAsync(
        PlanListQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(query.Page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(query.PageSize, 1);

        var plans = context.Plans.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            plans = plans.Where(plan => plan.Name.Contains(term));
        }
        if (query.DurationMonths is int months)
            plans = plans.Where(plan => plan.DurationMonths == months);
        if (!string.IsNullOrWhiteSpace(query.AccessScope))
            plans = plans.Where(plan => plan.AccessScope == query.AccessScope);
        if (query.IsPublished is bool published)
            plans = plans.Where(plan => plan.IsPublished == published);

        var total = await plans.CountAsync(cancellationToken);
        var offset = (long)(query.Page - 1) * query.PageSize;
        if (offset >= total)
            return new PagedResult<PlanListItem>([], total);

        var items = await plans.OrderBy(plan => plan.Name).ThenBy(plan => plan.Id)
            .Skip((int)offset)
            .Take(query.PageSize)
            .Select(plan => new PlanListItem(
                plan.Id, plan.Name, plan.Price, plan.DurationMonths, plan.IsPublished,
                plan.MaxFreezeDays, plan.MaxFreezes, plan.GuestPassQuota, plan.AccessScope))
            .ToListAsync(cancellationToken);

        return new PagedResult<PlanListItem>(items, total);
    }
}
