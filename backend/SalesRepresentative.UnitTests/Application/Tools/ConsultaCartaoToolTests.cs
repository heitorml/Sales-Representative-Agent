using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaCartaoService.Consulta;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class ConsultaCartaoToolTests
{
    [Fact]
    public async Task ConsultaCartaoAsync_ServicoRetornaCartao_DeveRetornarRespostaERepassarRequisicao()
    {
        var request = new RequestConsultaCartao { cpf = "12345678900" };
        var expected = new ResponseConsultaCartao { numeroCartao = "1234567890123456" };
        var service = new Mock<IConsultaCartao>();
        service.Setup(x => x.ConsultarCartao(request)).ReturnsAsync(expected);
        var tool = new ConsultaCartaoTool(service.Object, Mock.Of<ILogger<ConsultaCartaoTool>>());

        var result = await tool.ConsultaCartaoAsync(request);

        Assert.Same(expected, result);
        service.Verify(x => x.ConsultarCartao(request), Times.Once);
    }

    [Fact]
    public async Task ConsultaCartaoAsync_ServicoLancaExcecao_DevePropagarExcecao()
    {
        var request = new RequestConsultaCartao { cpf = "12345678900" };
        var exception = new InvalidOperationException("Falha na consulta");
        var service = new Mock<IConsultaCartao>();
        service.Setup(x => x.ConsultarCartao(request)).ThrowsAsync(exception);
        var tool = new ConsultaCartaoTool(service.Object, Mock.Of<ILogger<ConsultaCartaoTool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() => tool.ConsultaCartaoAsync(request));

        Assert.Same(exception, result);
    }
}
