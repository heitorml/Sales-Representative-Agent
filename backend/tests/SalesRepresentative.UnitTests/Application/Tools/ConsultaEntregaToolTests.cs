using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService;
using SalesRepresentative.Infrastructure.InternalServices.LogisticaService.Models;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class ConsultaEntregaToolTests
{
    [Fact]
    public async Task ConsultaEntregaAsync_ServicoRetornaEntregas_DeveRetornarRespostaERepassarFiltro()
    {
        var request = new DeliveryFilterRequest { Hawb = "123456789012345" };
        var expected = new DeliveryResponse();
        var service = new Mock<ILogisticaService>();
        service.Setup(x => x.GetDeliveries(request, CancellationToken.None)).ReturnsAsync(expected);
        var tool = new ConsultaEntregaTool(service.Object, Mock.Of<ILogger<ConsultaEntregaTool>>());

        var result = await tool.ConsultaEntregaAsync(request);

        Assert.Same(expected, result);
        service.Verify(x => x.GetDeliveries(request, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task ConsultaEntregaAsync_ServicoLancaExcecao_DevePropagarExcecao()
    {
        var request = new DeliveryFilterRequest { Hawb = "123456789012345" };
        var exception = new InvalidOperationException("Falha na consulta");
        var service = new Mock<ILogisticaService>();
        service.Setup(x => x.GetDeliveries(request, CancellationToken.None)).ThrowsAsync(exception);
        var tool = new ConsultaEntregaTool(service.Object, Mock.Of<ILogger<ConsultaEntregaTool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() => tool.ConsultaEntregaAsync(request));

        Assert.Same(exception, result);
    }
}
