using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TitanFitnessApi.Access;

namespace TitanFitnessApi.Controllers;

[ApiController, AllowAnonymous, Route("api/access"), EnableRateLimiting("access")]
public sealed class PasswordController(ManagerAccess access) : ControllerBase
{
    public sealed record Address([Required, EmailAddress, MaxLength(150)] string Email);
    public sealed record Verification([Required, EmailAddress, MaxLength(150)] string Email,
        [Required, RegularExpression("[0-9]{6}")] string Code, [Required, StringLength(128, MinimumLength = 10)] string Password);

    [HttpPost("code")]
    public async Task<IActionResult> RequestCode(Address input, CancellationToken token)
    {
        await access.RequestAsync(input.Email, false, token);
        return Accepted();
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> Confirm(Verification input, CancellationToken token)
    {
        await access.ConfirmAsync(input.Email, input.Code, input.Password, token);
        return NoContent();
    }
}
