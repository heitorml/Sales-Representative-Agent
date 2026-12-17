using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade;
using SalesRepresentative.Infrastructure.InternalServices.ConsultaElegibilidade.Elegibilidade;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class ConsultaElegibilidadeToolTests
{
    [Fact]
    public async Task ConsultaElegibilidade_ServicoRetornaResposta_DeveRetornarRespostaERepassarRequisicao()
    {
        var request = new EligibilityRequest { DocumentNumber = "12345678900" };
        using var expected = new HttpResponseMessage(System.Net.HttpStatusCode.OK);
        var service = new Mock<IEligibilityService>();
        service.Setup(x => x.GetEligibilityAsync(request)).ReturnsAsync(expected);
        var tool = new ConsultaElegibilidadeTool(service.Object, Mock.Of<ILogger<ConsultaElegibilidadeTool>>());

        var result = await tool.ConsultaElegibilidade(request);

        Assert.Same(expected, result);
        service.Verify(x => x.GetEligibilityAsync(request), Times.Once);
    }

    [Fact]
    public async Task ConsultaElegibilidade_ServicoLancaExcecao_DevePropagarExcecao()
    {
        var request = new EligibilityRequest { DocumentNumber = "12345678900" };
        var exception = new InvalidOperationException("Falha na consulta");
        var service = new Mock<IEligibilityService>();
        service.Setup(x => x.GetEligibilityAsync(request)).ThrowsAsync(exception);
        var tool = new ConsultaElegibilidadeTool(service.Object, Mock.Of<ILogger<ConsultaElegibilidadeTool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() => tool.ConsultaElegibilidade(request));

        Assert.Same(exception, result);
    }
}
