using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.Saldo;
using SalesRepresentative.Infrastructure.InternalServices.SaldoService.SaldoService;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class ConsultaSaldoToolTests
{
    [Fact]
    public async Task ConsultaSaldo_ServicoRetornaSaldo_DeveRetornarSaldoEConsultarCartaoInformado()
    {
        const string numeroCartao = "1234567890123456";
        var expected = new RetornoSaldo { cardbalance = "125.50" };
        var service = new Mock<ISaldoService>();
        service.Setup(x => x.GetSaldo(numeroCartao)).ReturnsAsync(expected);
        var tool = new ConsultaSaldoTool(service.Object, Mock.Of<ILogger<ConsultaCartaoTool>>());

        var result = await tool.ConsultaSaldo(numeroCartao);

        Assert.Same(expected, result);
        service.Verify(x => x.GetSaldo(numeroCartao), Times.Once);
    }

    [Fact]
    public async Task ConsultaSaldo_ServicoLancaExcecao_DevePropagarExcecao()
    {
        const string numeroCartao = "1234567890123456";
        var exception = new InvalidOperationException("Falha na consulta");
        var service = new Mock<ISaldoService>();
        service.Setup(x => x.GetSaldo(numeroCartao)).ThrowsAsync(exception);
        var tool = new ConsultaSaldoTool(service.Object, Mock.Of<ILogger<ConsultaCartaoTool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() => tool.ConsultaSaldo(numeroCartao));

        Assert.Same(exception, result);
    }
}
