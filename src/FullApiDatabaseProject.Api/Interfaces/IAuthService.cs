using FullApiDatabaseProject.Shared.Models.Auth;

namespace FullApiDatabaseProject.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
