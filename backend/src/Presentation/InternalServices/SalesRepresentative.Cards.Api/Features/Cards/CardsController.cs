using Microsoft.AspNetCore.Mvc;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Cards.Api.Features.Cards;

[ApiController]
[Route("api/internal/cards")]
public sealed class CardsController : ControllerBase
{
    private readonly ICardRepository _repository;

    public CardsController(ICardRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> Find([FromBody] RequestConsultaCartao request, CancellationToken cancellationToken)
    {
        var record = await _repository.FindByRequestAsync(request, cancellationToken);
        return record is null ? NotFound() : Ok(ToResponse(record));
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
    public async Task<IActionResult> CreateRecord([FromBody] CardRecord request, CancellationToken cancellationToken)
    {
        request.Id = Guid.NewGuid();
        await _repository.AddAsync(request, cancellationToken);
        return Created($"/api/internal/cards/records/{request.Id}", request);
    }

    [HttpPut("records/{id:guid}")]
    public async Task<IActionResult> UpdateRecord(Guid id, [FromBody] CardRecord request, CancellationToken cancellationToken)
    {
        request.Id = id;
        return await _repository.UpdateAsync(id, request, cancellationToken) ? Ok(request) : NotFound();
    }

    [HttpDelete("records/{id:guid}")]
    public async Task<IActionResult> DeleteRecord(Guid id, CancellationToken cancellationToken) =>
        await _repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();

    private static ResponseConsultaCartao ToResponse(CardRecord record) => new()
    {
        numeroCnpj = record.numeroCnpj,
        numeroContrato = record.numeroContrato,
        numeroCartao = record.numeroCartao,
        listagemCartoes = record.listagemCartoes,
        statusConta = record.statusConta,
        codigoProduto = record.codigoProduto,
        nomePortador = record.nomePortador,
        dataNascimentoPortador = record.dataNascimentoPortador,
        embossingContrato = record.embossingContrato,
        identificacaoPortador = record.identificacaoPortador,
        razaoSocialContrato = record.razaoSocialContrato
    };
}
