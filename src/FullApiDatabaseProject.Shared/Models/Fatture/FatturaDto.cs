namespace FullApiDatabaseProject.Shared.Models.Fatture;

public sealed class FatturaDto
{
    public int Id { get; set; }
    public string Stato { get; set; } = string.Empty;
    public DateTime DataEmissione { get; set; }
    public DateTime DataScadenza { get; set; }
    public string Servizio { get; set; } = string.Empty;
    public decimal PrezzoUnitario { get; set; }
    public int Quantita { get; set; }
    public decimal Totale => PrezzoUnitario * Quantita;
    public string NomeCliente { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
}
