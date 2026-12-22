using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Reissues.Api.Features.Reissues;

[ApiController]
[Route("api/internal/reissues")]
[Authorize(AuthenticationSchemes = "ReissueToken")]
public sealed class ReissuesController : ControllerBase
{
    private readonly IReissueRepository _repository;

    public ReissuesController(IReissueRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> RequestReissue(
        [FromQuery] string? cpf,
        [FromQuery] string? matricula,
        [FromQuery] string? nome,
        [FromQuery(Name = "dt_nascimento")] string? birthDate,
        [FromQuery] string? motivo,
        [FromHeader(Name = "product")] string? product,
        [FromHeader(Name = "card_number")] string? cardNumber,
        CancellationToken cancellationToken)
    {
        var record = new ReissueRecord
        {
            Id = Guid.NewGuid(),
            Cpf = cpf,
            Matricula = matricula,
            Nome = nome,
            DataNascimento = birthDate,
            Motivo = motivo,
            Produto = product ?? string.Empty,
            NumeroCartao = cardNumber,
            CreatedAtUtc = DateTime.UtcNow
        };
        await _repository.AddAsync(record, cancellationToken);
        var response = new RetornoSolicitacaoReemissao
        {
            Links = [new Link { rel = "confirm", href = $"/api/internal/reissues/{record.Id}", method = "POST" }]
        };
        return Created($"/api/internal/reissues/{record.Id}", response);
    }

    [HttpPost("{id:guid}")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken) =>
        await _repository.ConfirmAsync(id, cancellationToken)
            ? Ok("Solicitação de reemissão confirmada.")
            : NotFound();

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
    public async Task<IActionResult> CreateRecord([FromBody] ReissueRecord request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        request.CreatedAtUtc = DateTime.UtcNow;
        await _repository.AddAsync(request, cancellationToken);
        return Created($"/api/internal/reissues/records/{request.Id}", request);
    }

    [HttpPut("records/{id:guid}")]
    public async Task<IActionResult> UpdateRecord(Guid id, [FromBody] ReissueRecord request, CancellationToken cancellationToken)
    {
        request.Id = id;
        return await _repository.UpdateAsync(id, request, cancellationToken) ? Ok(request) : NotFound();
    }

    [HttpDelete("records/{id:guid}")]
    public async Task<IActionResult> DeleteRecord(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
