using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api")]
public sealed class WorkspaceController(WorkspaceService workspace) : ControllerBase
{
    [HttpGet("search")]
    public Task<List<WorkspaceService.Link>> Search([MaxLength(150)] string? search, CancellationToken token) =>
        workspace.SearchAsync(search, token);

    [HttpGet("reminders")]
    public Task<List<WorkspaceService.Link>> Reminders(CancellationToken token) =>
        workspace.RemindersAsync(token);

    [HttpGet("options/members")]
    public Task<List<WorkspaceService.Option>> Members([MaxLength(150)] string? search, CancellationToken token) =>
        workspace.ActiveMembersAsync(search, token);

    [HttpGet("options/trainers")]
    public Task<List<WorkspaceService.TrainerOption>> Trainers(CancellationToken token) => workspace.TrainersAsync(token);

    [HttpGet("options/plans")]
    public Task<List<WorkspaceService.PlanOption>> Plans(CancellationToken token) => workspace.PlansAsync(token);
}
