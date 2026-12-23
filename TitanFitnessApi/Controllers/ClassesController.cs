using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Classes;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/classes")]
public sealed class ClassesController(ClassSchedule service) : ControllerBase
{
    [HttpGet]
    public Task<ClassSchedule.SchedulePage> List(string? branch, DateOnly? date, CancellationToken token,
        [System.ComponentModel.DataAnnotations.Range(1, 10000000)] int page = 1,
        [System.ComponentModel.DataAnnotations.Range(1, 100)] int pageSize = 12, bool booking = false) =>
        service.ListAsync(branch, date, page, pageSize, booking, token);
}
