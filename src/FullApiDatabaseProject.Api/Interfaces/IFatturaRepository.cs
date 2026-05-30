using FullApiDatabaseProject.Api.Entities;

namespace FullApiDatabaseProject.Api.Interfaces;

public interface IFatturaRepository : IRepository<Fattura>
{
    Task<IReadOnlyList<Fattura>> SearchAsync(
        string? stato,
        string? cliente,
        CancellationToken cancellationToken = default);
}
