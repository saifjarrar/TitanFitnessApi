using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace TitanFitnessApi.Controllers;

[ApiController, Route("api/session")]
public sealed class SessionController(
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn) : ControllerBase
{
    public sealed record Credentials([Required, EmailAddress, MaxLength(150)] string Email,
        [Required, MaxLength(128)] string Password);

    [AllowAnonymous, HttpGet]
    public IActionResult Current() =>
        Ok(new { email = User.HasClaim("portal", "manager") ? User.Identity?.Name : null });

    [AllowAnonymous, HttpPost("login"), EnableRateLimiting("access")]
    public async Task<IActionResult> Login(Credentials input)
    {
        var manager = await users.FindByNameAsync(input.Email.Trim());
        if (manager is null || !manager.EmailConfirmed ||
            !(await users.GetClaimsAsync(manager)).Any(c => c.Type == "portal" && c.Value == "manager"))
            return Unauthorized();
        var result = await signIn.PasswordSignInAsync(manager, input.Password, false, lockoutOnFailure: true);
        if (!result.Succeeded) return Unauthorized();
        return Ok(new { email = manager.UserName });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return NoContent();
    }
}
