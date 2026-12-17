using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;

namespace SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService
{
    /// <summary>Define a consulta do saldo de um cartão.</summary>
    public interface ISaldoService
    {
        /// <summary>Obtém o saldo associado ao número de cartão informado.</summary>
        /// <param name="cardNumber">O número do cartão consultado.</param>
        /// <returns>Os dados de saldo retornados pelo serviço.</returns>
        Task<RetornoSaldo> GetSaldo(string cardNumber);
    }
}
