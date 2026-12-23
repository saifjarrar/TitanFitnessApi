using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Members;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/members/{id}/freezes")]
public sealed class FreezeController(FreezeService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Schedule(string id, FreezeInput input, CancellationToken token)
    {
        await service.ScheduleAsync(id, input, token);
        return NoContent();
    }
}
