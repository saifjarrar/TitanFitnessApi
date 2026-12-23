using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Plans;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/plans")]
public sealed class PlanDetailsController(PlanDetailsService service) : ControllerBase
{
    [HttpGet("{id}")]
    public Task<PlanListItem> Get(string id, CancellationToken token) => service.GetAsync(id, token);

    [HttpPost]
    public async Task<IActionResult> Create(PlanInput input, CancellationToken token)
    {
        var created = await service.SaveAsync(null, input, token);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public Task<PlanListItem> Update(string id, PlanInput input, CancellationToken token) =>
        service.SaveAsync(id, input, token);
}
