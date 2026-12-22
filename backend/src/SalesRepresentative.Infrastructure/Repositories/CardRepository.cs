using Microsoft.EntityFrameworkCore;
using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;
using SalesRepresentative.Infrastructure.Persistence;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Repositories;

internal sealed class CardRepository(CardDbContext context) : EfRepository<CardRecord, CardDbContext>(context), ICardRepository
{
    public Task<CardRecord?> FindByRequestAsync(RequestConsultaCartao request, CancellationToken cancellationToken = default) =>
        Set.AsNoTracking()
        .FirstOrDefaultAsync(
            record =>  record.cpf == request.cpf 
            && record.dataNascimento == request.dataNascimento 
            && record.produto == request.produto
            && record.origemSolicitacao == request.origemSolicitacao 
            && record.idUnicoSolicitacao == request.idUnicoSolicitacao,
            cancellationToken);
}
