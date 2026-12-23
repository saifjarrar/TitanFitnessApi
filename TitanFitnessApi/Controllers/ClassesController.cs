using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Classes;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/classes")]
public sealed class ClassesController(ClassSchedule service) : ControllerBase
{
    [HttpGet]
    public Task<List<ClassItem>> List(CancellationToken token) => service.ListAsync(token);
}
