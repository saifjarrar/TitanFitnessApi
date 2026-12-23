using TitanFitnessApi.Entities.Common;
using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/dashboard")]
public sealed class DashboardController(DashboardService dashboard) : ControllerBase
{
    [HttpGet]
    public Task<DashboardService.Overview> Get(CancellationToken token, int days = 7) =>
        dashboard.GetAsync(days, token);

    [HttpGet("visits")]
    public Task<PagedResult<DashboardService.RecentVisit>> Visits(
        [System.ComponentModel.DataAnnotations.Range(1, 10000000)] int page, CancellationToken token) =>
        dashboard.RecentAsync(page, token);
}
