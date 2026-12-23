using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Members;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/members")]
public sealed class MembersController(MemberDirectory service) : ControllerBase
{
    [HttpGet]
    public Task<List<MemberItem>> List(CancellationToken token) => service.ListAsync(token);

    [HttpPost]
    public async Task<IActionResult> Register(Registration input, CancellationToken token)
    {
        var member = await service.RegisterAsync(input, token);
        return Created($"/api/members/{member.Id}", member);
    }
}
