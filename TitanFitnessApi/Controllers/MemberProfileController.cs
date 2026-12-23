using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Services;
using TitanFitnessApi.Entities.DTOs.Members;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/members/{id}")]
public sealed class MemberProfileController(MemberProfileService service) : ControllerBase
{
    [HttpGet]
    public Task<MemberItem> Get(string id, CancellationToken token) => service.GetAsync(id, token);

    [HttpPut]
    public Task<MemberItem> Update(string id, MemberContact input, CancellationToken token) =>
        service.UpdateAsync(id, input, token);
}
