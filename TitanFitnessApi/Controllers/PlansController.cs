using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Entities.Common;
using TitanFitnessApi.Entities.DTOs.Plans;
using TitanFitnessApi.Services.Interfaces;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/plans")]
public sealed class PlansController(IPlanService plans) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<PlanListItem>>> List(
        [FromQuery] PlanListQuery query, CancellationToken token)
    {
        if (query.Page < 1 || query.PageSize is < 1 or > 200)
            return BadRequest(new { detail = "Use a positive page and a page size from 1 to 200." });

        return Ok(await plans.ListAsync(query, token));
    }
}
