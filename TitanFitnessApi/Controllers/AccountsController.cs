using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TitanFitnessApi.Access;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/accounts"), Authorize(Policy = ManagerAccounts.OwnerPolicy)]
public sealed class AccountsController(ManagerAccounts accounts) : ControllerBase
{
    public sealed record AccessChange([Required] bool? Disabled);

    [HttpGet]
    public Task<List<ManagerAccounts.Account>> List(CancellationToken token) => accounts.ListAsync(token);

    [HttpPut("{id}/access")]
    public async Task<IActionResult> ChangeAccess(string id, AccessChange change, CancellationToken token)
    {
        await accounts.SetDisabledAsync(id, change.Disabled!.Value, User, token);
        return NoContent();
    }
}
