using FullApiDatabaseProject.Api.Entities;
using FullApiDatabaseProject.Api.Interfaces;
using FullApiDatabaseProject.Shared.Models.Fatture;

namespace FullApiDatabaseProject.Api.Services;

public sealed class FatturaService(IFatturaRepository repository) : IFatturaService
{
    public async Task<IReadOnlyList<FatturaDto>> GetAsync(string? stato, string? cliente, CancellationToken ct = default) =>
        (await repository.SearchAsync(stato, cliente, ct)).Select(ToDto).ToList();

    public async Task<FatturaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        Fattura? entity = await repository.GetByIdAsync(id, ct);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<FatturaDto> CreateAsync(CreateFatturaRequest request, CancellationToken ct = default)
    {
        Fattura entity = Map(request, new Fattura());
        await repository.AddAsync(entity, ct);
        await repository.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<FatturaDto?> UpdateAsync(int id, UpdateFatturaRequest request, CancellationToken ct = default)
    {
        Fattura? entity = await repository.GetByIdAsync(id, ct);
        if (entity is null) return null;

        Map(request, entity);
        repository.Update(entity);
        await repository.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        Fattura? entity = await repository.GetByIdAsync(id, ct);
        if (entity is null) return false;

        repository.Remove(entity);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static Fattura Map(CreateFatturaRequest request, Fattura entity)
    {
        entity.Stato = request.Stato.Trim();
        entity.DataEmissione = request.DataEmissione.Date;
        entity.DataScadenza = request.DataScadenza.Date;
        entity.Servizio = request.Servizio.Trim();
        entity.PrezzoUnitario = request.PrezzoUnitario;
        entity.Quantita = request.Quantita;
        entity.NomeCliente = request.NomeCliente.Trim();
        entity.Email = request.Email.Trim();
        entity.Telefono = request.Telefono.Trim();
        return entity;
    }

    private static FatturaDto ToDto(Fattura entity) => new()
    {
        Id = entity.Id,
        Stato = entity.Stato,
        DataEmissione = entity.DataEmissione,
        DataScadenza = entity.DataScadenza,
        Servizio = entity.Servizio,
        PrezzoUnitario = entity.PrezzoUnitario,
        Quantita = entity.Quantita,
        NomeCliente = entity.NomeCliente,
        Email = entity.Email,
        Telefono = entity.Telefono
    };
}
