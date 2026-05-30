using FullApiDatabaseProject.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FullApiDatabaseProject.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<Utente> hasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Utenti.AnyAsync())
        {
            Utente admin = new()
            {
                Username = "admin",
                Email = "admin@fullapi.local",
                Ruolo = "Amministratore"
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            Utente user = new()
            {
                Username = "utente",
                Email = "user@fullapi.local",
                Ruolo = "Utente"
            };
            user.PasswordHash = hasher.HashPassword(user, "User123!");

            db.Utenti.AddRange(admin, user);
        }

        if (!await db.Fatture.AnyAsync())
        {
            db.Fatture.AddRange(
                new Fattura
                {
                    Stato = "Pagata",
                    DataEmissione = DateTime.Today.AddDays(-18),
                    DataScadenza = DateTime.Today.AddDays(12),
                    Servizio = "Sviluppo Web API",
                    PrezzoUnitario = 650m,
                    Quantita = 1,
                    NomeCliente = "Cyber Studio SRL",
                    Email = "billing@cyberstudio.local",
                    Telefono = "+39 020000001"
                },
                new Fattura
                {
                    Stato = "In attesa",
                    DataEmissione = DateTime.Today.AddDays(-5),
                    DataScadenza = DateTime.Today.AddDays(25),
                    Servizio = "Database SQL Server",
                    PrezzoUnitario = 95m,
                    Quantita = 8,
                    NomeCliente = "Neon Systems",
                    Email = "amministrazione@neonsystems.local",
                    Telefono = "+39 020000002"
                });
        }

        await db.SaveChangesAsync();
    }
}
