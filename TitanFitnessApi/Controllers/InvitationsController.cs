using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TitanFitnessApi.Access;

namespace TitanFitnessApi.Controllers;

[Authorize(Policy = ManagerAccounts.OwnerPolicy)]
[ApiController, Route("api/invitations"), EnableRateLimiting("access")]
public sealed class InvitationsController(ManagerAccess access) : ControllerBase
{
    public sealed record Invitation([Required, EmailAddress, MaxLength(150)] string Email);

    [HttpPost]
    public async Task<IActionResult> Invite(Invitation input, CancellationToken token)
    {
        await access.RequestAsync(input.Email, true, token);
        return Accepted();
    }
}
