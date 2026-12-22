using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Balance.Api.Features.Balance;

[ApiController]
[Route("api/internal/balances")]
[Authorize(AuthenticationSchemes = "BalanceToken")]
public sealed class BalanceController : ControllerBase
{
    private readonly IBalanceRepository _repository;

    public BalanceController(IBalanceRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetBalance(
        [FromHeader(Name = "card_number")] string? cardNumber,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            return BadRequest("The card_number header is required.");

        var record = await _repository.FindByCardNumberAsync(cardNumber, cancellationToken);

        return record is null ? 
            NotFound() : 
            Ok(new RetornoSaldo { cardbalance = record.CardBalance });
    }

    [HttpGet("records")]
    public async Task<IActionResult> ListRecords(CancellationToken cancellationToken) =>
        Ok(await _repository.ListAsync(cancellationToken));

    [HttpGet("records/{id:guid}")]
    public async Task<IActionResult> GetRecord(Guid id, CancellationToken cancellationToken)
    {
        var record = await _repository.GetByIdAsync(id, cancellationToken);
       
        return record is null ? 
            NotFound() : 
            Ok(record);
    }

    [HttpPost("records")]
    public async Task<IActionResult> CreateRecord([FromBody] BalanceRecord request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.UpdatedAtUtc = DateTime.UtcNow;

        await _repository.AddAsync(request, cancellationToken);

        return Created($"/api/internal/balances/records/{request.Id}", request);
    }

    [HttpPut("records/{id:guid}")]
    public async Task<IActionResult> UpdateRecord(Guid id, [FromBody] BalanceRecord request, CancellationToken cancellationToken)
    {
        request.Id = id;
        request.UpdatedAtUtc = DateTime.UtcNow;

        return await _repository
            .UpdateAsync(id, request, cancellationToken) ? 
                Ok(request) : 
                NotFound();
    }

    [HttpDelete("records/{id:guid}")]
    public async Task<IActionResult> DeleteRecord(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
