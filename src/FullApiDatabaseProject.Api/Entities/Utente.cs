using System.ComponentModel.DataAnnotations;

namespace FullApiDatabaseProject.Api.Entities;

public sealed class Utente
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Ruolo { get; set; } = "Utente";

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
