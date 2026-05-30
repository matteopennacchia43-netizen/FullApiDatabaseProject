using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FullApiDatabaseProject.Api.Entities;

public sealed class Fattura
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string Stato { get; set; } = "Bozza";

    public DateTime DataEmissione { get; set; }
    public DateTime DataScadenza { get; set; }

    [Required, StringLength(160)]
    public string Servizio { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PrezzoUnitario { get; set; }

    public int Quantita { get; set; }

    [Required, StringLength(120)]
    public string NomeCliente { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Telefono { get; set; } = string.Empty;

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
