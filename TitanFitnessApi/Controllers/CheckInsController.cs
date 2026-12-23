using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.CheckIns;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/check-ins")]
public sealed class CheckInsController(CheckInService service) : ControllerBase
{
    [HttpGet]
    public Task<List<Visit>> List(string? memberId, CancellationToken token,
        [System.ComponentModel.DataAnnotations.Range(1, 10000000)] int page = 1,
        [System.ComponentModel.DataAnnotations.Range(1, 100)] int pageSize = 10) =>
        service.ListAsync(memberId, page, pageSize, token);

    [HttpPost]
    public async Task<IActionResult> Create(VisitInput input, CancellationToken token) =>
        StatusCode(201, await service.CreateAsync(input, token));
}
