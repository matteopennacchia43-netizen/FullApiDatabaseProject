using System.ComponentModel.DataAnnotations;

namespace FullApiDatabaseProject.MauiBlazor.ViewModels;

public sealed class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "admin@fullapi.local";

    [Required]
    public string Password { get; set; } = "Admin123!";
}
