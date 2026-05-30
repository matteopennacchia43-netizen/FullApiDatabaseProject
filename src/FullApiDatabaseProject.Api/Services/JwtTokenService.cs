using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FullApiDatabaseProject.Api.Configuration;
using FullApiDatabaseProject.Api.Entities;
using FullApiDatabaseProject.Api.Interfaces;
using FullApiDatabaseProject.Shared.Models.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FullApiDatabaseProject.Api.Services;

public sealed class JwtTokenService(IOptions<JwtOptions> options) : IJwtTokenService
{
    private readonly JwtOptions _settings = options.Value;

    public AuthResponse CreateToken(Utente user)
    {
        DateTime expiresUtc = DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes);
        Claim[] claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Ruolo),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];

        SigningCredentials credentials = new(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key)),
            SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresUtc,
            signingCredentials: credentials);

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresUtc = expiresUtc,
            Username = user.Username,
            Ruolo = user.Ruolo
        };
    }
}
