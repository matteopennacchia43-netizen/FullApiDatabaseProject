using FullApiDatabaseProject.Shared.Models.Fatture;

namespace FullApiDatabaseProject.Api.Interfaces;

public interface IFatturaService
{
    Task<IReadOnlyList<FatturaDto>> GetAsync(string? stato, string? cliente, CancellationToken ct = default);
    Task<FatturaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<FatturaDto> CreateAsync(CreateFatturaRequest request, CancellationToken ct = default);
    Task<FatturaDto?> UpdateAsync(int id, UpdateFatturaRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
