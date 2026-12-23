using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Trainers;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/trainers")]
public sealed class TrainersController(TrainerDirectory service) : ControllerBase
{
    [HttpGet]
    public Task<List<TrainerItem>> List(CancellationToken token) => service.ListAsync(token);
}
