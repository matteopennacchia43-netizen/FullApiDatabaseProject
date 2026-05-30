using FullApiDatabaseProject.Api.Data;
using FullApiDatabaseProject.Api.Entities;
using FullApiDatabaseProject.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FullApiDatabaseProject.Api.Repositories;

public sealed class FatturaRepository(AppDbContext db) : Repository<Fattura>(db), IFatturaRepository
{
    public async Task<IReadOnlyList<Fattura>> SearchAsync(
        string? stato,
        string? cliente,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Fattura> query = Set.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(stato))
            query = query.Where(x => x.Stato.Contains(stato));

        if (!string.IsNullOrWhiteSpace(cliente))
            query = query.Where(x => x.NomeCliente.Contains(cliente));

        return await query
            .OrderByDescending(x => x.DataEmissione)
            .ToListAsync(cancellationToken);
    }
}
