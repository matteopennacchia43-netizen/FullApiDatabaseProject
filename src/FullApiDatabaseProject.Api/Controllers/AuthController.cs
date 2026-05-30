using FullApiDatabaseProject.Api.Interfaces;
using FullApiDatabaseProject.Shared.Models;
using FullApiDatabaseProject.Shared.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullApiDatabaseProject.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request, CancellationToken ct)
    {
        AuthResponse? response = await authService.LoginAsync(request, ct);
        return response is null
            ? Unauthorized(ApiResponse<AuthResponse>.Fail("Email o password non validi."))
            : Ok(ApiResponse<AuthResponse>.Ok(response, "Login eseguito."));
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(RegisterRequest request, CancellationToken ct)
    {
        AuthResponse? response = await authService.RegisterAsync(request, ct);
        return response is null
            ? Conflict(ApiResponse<AuthResponse>.Fail("Username o email già registrati."))
            : Ok(ApiResponse<AuthResponse>.Ok(response, "Registrazione completata."));
    }
}
