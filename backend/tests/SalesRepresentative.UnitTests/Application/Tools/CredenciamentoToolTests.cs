using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento;
using SalesRepresentative.Infrastructure.InternalServices.Credenciamento.Credenciamento;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class CredenciamentoToolTests
{
    [Fact]
    public async Task CredenciamentoAsync_ServicoRetornaResposta_DeveRetornarRespostaERepassarRequisicao()
    {
        var request = new RequestHabilitacao { documentNumber = "12345678900" };
        using var expected = new HttpResponseMessage(System.Net.HttpStatusCode.Accepted);
        var service = new Mock<ICredenciamentoService>();
        service.Setup(x => x.RequestHabilitacao(request)).ReturnsAsync(expected);
        var tool = new CredenciamentoTool(service.Object, Mock.Of<ILogger<CredenciamentoTool>>());

        var result = await tool.CredenciamentoAsync(request);

        Assert.Same(expected, result);
        service.Verify(x => x.RequestHabilitacao(request), Times.Once);
    }

    [Fact]
    public async Task CredenciamentoAsync_ServicoLancaExcecao_DevePropagarExcecao()
    {
        var request = new RequestHabilitacao { documentNumber = "12345678900" };
        var exception = new InvalidOperationException("Falha no credenciamento");
        var service = new Mock<ICredenciamentoService>();
        service.Setup(x => x.RequestHabilitacao(request)).ThrowsAsync(exception);
        var tool = new CredenciamentoTool(service.Object, Mock.Of<ILogger<CredenciamentoTool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() => tool.CredenciamentoAsync(request));

        Assert.Same(exception, result);
    }
}
