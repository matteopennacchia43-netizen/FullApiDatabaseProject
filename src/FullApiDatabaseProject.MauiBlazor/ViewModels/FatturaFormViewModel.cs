using FullApiDatabaseProject.Shared.Models.Fatture;

namespace FullApiDatabaseProject.MauiBlazor.ViewModels;

public sealed class FatturaFormViewModel : CreateFatturaRequest
{
    public FatturaFormViewModel()
    {
        Stato = "In attesa";
        DataEmissione = DateTime.Today;
        DataScadenza = DateTime.Today.AddDays(30);
        Quantita = 1;
    }
}
