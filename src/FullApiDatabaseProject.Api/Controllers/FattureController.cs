using FullApiDatabaseProject.Api.Interfaces;
using FullApiDatabaseProject.Shared.Models;
using FullApiDatabaseProject.Shared.Models.Fatture;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FullApiDatabaseProject.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/fatture")]
public sealed class FattureController(IFatturaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FatturaDto>>>> Get(
        [FromQuery] string? stato,
        [FromQuery] string? cliente,
        CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<FatturaDto>>.Ok(await service.GetAsync(stato, cliente, ct)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<FatturaDto>>> GetById(int id, CancellationToken ct)
    {
        FatturaDto? dto = await service.GetByIdAsync(id, ct);
        return dto is null
            ? NotFound(ApiResponse<FatturaDto>.Fail("Fattura non trovata."))
            : Ok(ApiResponse<FatturaDto>.Ok(dto));
    }

    [Authorize(Roles = "Amministratore")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<FatturaDto>>> Create(CreateFatturaRequest request, CancellationToken ct)
    {
        FatturaDto dto = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, ApiResponse<FatturaDto>.Ok(dto, "Fattura creata."));
    }

    [Authorize(Roles = "Amministratore")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<FatturaDto>>> Update(int id, UpdateFatturaRequest request, CancellationToken ct)
    {
        FatturaDto? dto = await service.UpdateAsync(id, request, ct);
        return dto is null
            ? NotFound(ApiResponse<FatturaDto>.Fail("Fattura non trovata."))
            : Ok(ApiResponse<FatturaDto>.Ok(dto, "Fattura aggiornata."));
    }

    [Authorize(Roles = "Amministratore")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
