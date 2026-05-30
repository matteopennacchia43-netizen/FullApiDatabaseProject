namespace FullApiDatabaseProject.Shared.Models.Auth;

public sealed class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresUtc { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Ruolo { get; set; } = string.Empty;
}
