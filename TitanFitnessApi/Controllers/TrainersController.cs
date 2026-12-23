using TitanFitnessApi.Entities.Common;
using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Trainers;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/trainers")]
public sealed class TrainersController(TrainerDirectory service) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<TrainerItem>> List([FromQuery] DirectoryQuery query, CancellationToken token) =>
        service.ListAsync(query, token);
}
