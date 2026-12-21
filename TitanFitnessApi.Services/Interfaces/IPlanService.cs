using TitanFitnessApi.Entities.Common;
using TitanFitnessApi.Entities.DTOs.Plans;

namespace TitanFitnessApi.Services.Interfaces;

public interface IPlanService
{
    Task<PagedResult<PlanListItem>> ListAsync(
        PlanListQuery query, CancellationToken cancellationToken = default);
}
