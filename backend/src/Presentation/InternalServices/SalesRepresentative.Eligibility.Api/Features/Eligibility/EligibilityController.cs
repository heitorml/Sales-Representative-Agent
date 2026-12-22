using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Eligibility.Api.Features.Eligibility;

[ApiController]
[Route("api/internal/eligibility")]
[Authorize(AuthenticationSchemes = "EligibilityBasic")]
public sealed class EligibilityController : ControllerBase
{
    private readonly IEligibilityRepository _repository;

    public EligibilityController(IEligibilityRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Check([FromBody] EligibilityRequest request, CancellationToken cancellationToken)
    {
        var record = await _repository.FindByDocumentNumberAsync(request.DocumentNumber, cancellationToken);
        return record is null ? NotFound() : Content(record.ResponseJson, "application/json");
    }

    [HttpGet("records")]
    public async Task<IActionResult> ListRecords(CancellationToken cancellationToken) =>
        Ok(await _repository.ListAsync(cancellationToken));

    [HttpGet("records/{id:guid}")]
    public async Task<IActionResult> GetRecord(Guid id, CancellationToken cancellationToken)
    {
        var record = await _repository.GetByIdAsync(id, cancellationToken);
        return record is null ? NotFound() : Ok(record);
    }

    [HttpPost("records")]
    public async Task<IActionResult> CreateRecord([FromBody] EligibilityRecord request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.CreatedAtUtc = DateTime.UtcNow;
        await _repository.AddAsync(request, cancellationToken);
        return Created($"/api/internal/eligibility/records/{request.Id}", request);
    }

    [HttpPut("records/{id:guid}")]
    public async Task<IActionResult> UpdateRecord(Guid id, [FromBody] EligibilityRecord request, CancellationToken cancellationToken)
    {
        request.Id = id;
        request.CreatedAtUtc = DateTime.UtcNow;
        return await _repository.UpdateAsync(id, request, cancellationToken) ? Ok(request) : NotFound();
    }

    [HttpDelete("records/{id:guid}")]
    public async Task<IActionResult> DeleteRecord(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
