using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Logistics.Api.Features.Logistics;

[ApiController]
[Route("api/internal/deliveries")]
public sealed class LogisticsController : ControllerBase
{
    private readonly ILogisticsRepository _repository;

    public LogisticsController(ILogisticsRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] DeliveryFilterRequest filter, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(filter.Hawb) && string.IsNullOrWhiteSpace(filter.NomeColaborador)
            && filter.Pedido == 0 && string.IsNullOrWhiteSpace(filter.RazaoSocialCliente)
            && string.IsNullOrWhiteSpace(filter.CnpjCliente))
            return BadRequest("At least one delivery filter must be provided.");

        var matches = await _repository.SearchAsync(filter, cancellationToken);
        var deliveries = matches
            .SelectMany(record => JsonSerializer.Deserialize<List<DeliveryListResponse>>(record.DeliveriesJson) ?? [])
            .ToList();
        return Ok(new DeliveryResponse { Items = deliveries });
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
    public async Task<IActionResult> CreateRecord([FromBody] LogisticsRecord request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.CreatedAtUtc = DateTime.UtcNow;
        await _repository.AddAsync(request, cancellationToken);
        return Created($"/api/internal/deliveries/records/{request.Id}", request);
    }

    [HttpPut("records/{id:guid}")]
    public async Task<IActionResult> UpdateRecord(Guid id, [FromBody] LogisticsRecord request, CancellationToken cancellationToken)
    {
        request.Id = id;
        return await _repository.UpdateAsync(id, request, cancellationToken) ? Ok(request) : NotFound();
    }

    [HttpDelete("records/{id:guid}")]
    public async Task<IActionResult> DeleteRecord(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
