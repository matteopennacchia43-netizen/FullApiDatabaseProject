using FullApiDatabaseProject.Api.Data;
using FullApiDatabaseProject.Api.Entities;
using FullApiDatabaseProject.Api.Interfaces;
using FullApiDatabaseProject.Shared.Models.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FullApiDatabaseProject.Api.Services;

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<Utente> passwordHasher,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        Utente? user = await db.Utenti.SingleOrDefaultAsync(x => x.Email == normalizedEmail, ct);
        if (user is null) return null;

        PasswordVerificationResult result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        return result == PasswordVerificationResult.Failed ? null : jwtTokenService.CreateToken(user);
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        string username = request.Username.Trim();

        if (await db.Utenti.AnyAsync(x => x.Email == normalizedEmail || x.Username == username, ct))
            return null;

        Utente user = new()
        {
            Username = username,
            Email = normalizedEmail,
            Ruolo = "Utente"
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        db.Utenti.Add(user);
        await db.SaveChangesAsync(ct);
        return jwtTokenService.CreateToken(user);
    }
}
