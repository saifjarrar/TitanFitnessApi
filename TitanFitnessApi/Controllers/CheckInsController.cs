using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.CheckIns;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/check-ins")]
public sealed class CheckInsController(CheckInService service) : ControllerBase
{
    [HttpGet]
    public Task<List<Visit>> List(CancellationToken token) => service.ListAsync(token);

    [HttpPost]
    public async Task<IActionResult> Create(VisitInput input, CancellationToken token) =>
        StatusCode(201, await service.CreateAsync(input, token));
}
