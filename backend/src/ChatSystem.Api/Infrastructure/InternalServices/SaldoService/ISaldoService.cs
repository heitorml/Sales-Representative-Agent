using Eva.Infrastructure.InternalServices.SaldoService.Saldo;

namespace Eva.Infrastructure.InternalServices.SaldoService.SaldoService
{
    public interface ISaldoService
    {
        public Task<RetornoSaldo> GetSaldo(string cardNumber);
    }
}
