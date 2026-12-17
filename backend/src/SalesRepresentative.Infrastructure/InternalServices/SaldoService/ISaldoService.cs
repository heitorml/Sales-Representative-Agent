using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;

namespace SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService
{
    public interface ISaldoService
    {
        public Task<RetornoSaldo> GetSaldo(string cardNumber);
    }
}
