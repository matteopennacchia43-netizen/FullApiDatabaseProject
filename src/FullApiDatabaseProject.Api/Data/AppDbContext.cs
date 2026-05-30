using FullApiDatabaseProject.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace FullApiDatabaseProject.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Utente> Utenti => Set<Utente>();
    public DbSet<Fattura> Fatture => Set<Fattura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Utente>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Utente>()
            .HasIndex(x => x.Username)
            .IsUnique();

        modelBuilder.Entity<Fattura>()
            .Property(x => x.PrezzoUnitario)
            .HasPrecision(18, 2);

        base.OnModelCreating(modelBuilder);
    }
}
