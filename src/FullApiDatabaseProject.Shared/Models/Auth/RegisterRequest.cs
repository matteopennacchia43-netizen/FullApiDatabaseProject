using System.ComponentModel.DataAnnotations;

namespace FullApiDatabaseProject.Shared.Models.Auth;

public sealed class RegisterRequest
{
    [Required(ErrorMessage = "Il nome utente è obbligatorio.")]
    [StringLength(60, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email è obbligatoria.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La password è obbligatoria.")]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
