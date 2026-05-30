using FullApiDatabaseProject.Api.Entities;
using FullApiDatabaseProject.Shared.Models.Auth;

namespace FullApiDatabaseProject.Api.Interfaces;

public interface IJwtTokenService
{
    AuthResponse CreateToken(Utente user);
}
