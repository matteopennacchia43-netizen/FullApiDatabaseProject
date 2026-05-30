using System.ComponentModel.DataAnnotations;
using FullApiDatabaseProject.Shared.Validation;

namespace FullApiDatabaseProject.Shared.Models.Fatture;

public class CreateFatturaRequest
{
    [Required, StringLength(30)]
    public string Stato { get; set; } = "Bozza";

    [Required]
    public DateTime DataEmissione { get; set; } = DateTime.Today;

    [Required]
    [DateAfter(nameof(DataEmissione), ErrorMessage = "La data di scadenza deve essere successiva alla data di emissione.")]
    public DateTime DataScadenza { get; set; } = DateTime.Today.AddDays(30);

    [Required, StringLength(160)]
    public string Servizio { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal PrezzoUnitario { get; set; }

    [Range(1, 100000)]
    public int Quantita { get; set; } = 1;

    [Required, StringLength(120)]
    public string NomeCliente { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Telefono { get; set; } = string.Empty;
}


