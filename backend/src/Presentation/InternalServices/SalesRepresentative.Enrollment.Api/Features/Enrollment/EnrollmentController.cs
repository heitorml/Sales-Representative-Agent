using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Enrollment.Api.Features.Enrollment;

[ApiController]
[Route("api/internal/enrollments")]
[Authorize(AuthenticationSchemes = "EnrollmentBasic")]
public sealed class EnrollmentController : ControllerBase
{
    private readonly IEnrollmentRepository _repository;

    public EnrollmentController(IEnrollmentRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEnrollment(
        [FromBody] RequestHabilitacao request, 
        CancellationToken cancellationToken)
    {
        var record = ToRecord(request);
        await _repository.AddAsync(record, cancellationToken);
       
        return Created($"/api/internal/enrollments/records/{record.Id}",
            new ResponseHabilitacao 
            {  
                id = record.Id.ToString(), 
                success = true, 
                message = "Solicitação de credenciamento registrada." 
            });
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
    public async Task<IActionResult> CreateRecord([FromBody] EnrollmentRecord request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.CreatedAtUtc = DateTime.UtcNow;
        await _repository.AddAsync(request, cancellationToken);
        return Created($"/api/internal/enrollments/records/{request.Id}", request);
    }

    [HttpPut("records/{id:guid}")]
    public async Task<IActionResult> UpdateRecord(Guid id, [FromBody] EnrollmentRecord request, CancellationToken cancellationToken)
    {
        request.Id = id;
        request.CreatedAtUtc = DateTime.UtcNow;
        return await _repository.UpdateAsync(id, request, cancellationToken) ? Ok(request) : NotFound();
    }

    [HttpDelete("records/{id:guid}")]
    public async Task<IActionResult> DeleteRecord(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();

    private static EnrollmentRecord ToRecord(RequestHabilitacao request) => new()
    {
        Id = Guid.NewGuid(),
        documentNumber = request.documentNumber,
        uuid = request.uuid,
        serparPromotional = request.serparPromotional,
        ContactJson = JsonSerializer.Serialize(request.contact),
        BankDataJson = JsonSerializer.Serialize(request.bankData),
        AffiliationsJson = JsonSerializer.Serialize(request.affiliations),
        CreatedAtUtc = DateTime.UtcNow
    };
}
