using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureAuth.API.DTOs;
using SecureAuth.API.Services;

namespace SecureAuth.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest dto)
        => Ok(await auth.RegisterAsync(dto));

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest dto)
        => Ok(await auth.LoginAsync(dto));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest dto)
        => Ok(await auth.RefreshAsync(dto.RefreshToken));

    [Authorize]
    [HttpPost("revoke")]
    public async Task<IActionResult> Revoke()
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        await auth.RevokeAsync(userId);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value);
        var perms = User.FindAll("permission").Select(c => c.Value);
        return Ok(new { email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value, roles, permissions = perms });
    }
}
