namespace FullApiDatabaseProject.MauiBlazor.Services;

public sealed class SessionState
{
    public string Token { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string Ruolo { get; private set; } = string.Empty;
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token);

    public void SetSession(string token, string username, string ruolo)
    {
        Token = token;
        Username = username;
        Ruolo = ruolo;
    }

    public void Logout()
    {
        Token = string.Empty;
        Username = string.Empty;
        Ruolo = string.Empty;
    }
}
