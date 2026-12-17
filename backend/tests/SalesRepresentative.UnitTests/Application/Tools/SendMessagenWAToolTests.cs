using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp;
using SalesRepresentative.Infrastructure.ExternalServices.WhatsApp.Responses;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class SendMessagenWAToolTests
{
    [Fact]
    public async Task EnviarMessagemResposta_ServicoRetornaConfirmacao_DeveRetornarConfirmacaoERepassarTemplate()
    {
        var request = new ReservationTemplate { Name = "reservation_confirmation" };
        const string expected = "Mensagem enviada";
        var service = new Mock<IWhatsAppService>();
        service.Setup(x => x.SendMessageAsync(request)).ReturnsAsync(expected);
        var tool = new SendMessagenWATool(service.Object, Mock.Of<ILogger<SendMessagenWATool>>());

        var result = await tool.EnviarMessagemResposta(request);

        Assert.Equal(expected, result);
        service.Verify(x => x.SendMessageAsync(request), Times.Once);
    }

    [Fact]
    public async Task EnviarMessagemResposta_ServicoLancaExcecao_DevePropagarExcecao()
    {
        var request = new ReservationTemplate { Name = "reservation_confirmation" };
        var exception = new InvalidOperationException("Falha ao enviar mensagem");
        var service = new Mock<IWhatsAppService>();
        service.Setup(x => x.SendMessageAsync(request)).ThrowsAsync(exception);
        var tool = new SendMessagenWATool(service.Object, Mock.Of<ILogger<SendMessagenWATool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() => tool.EnviarMessagemResposta(request));

        Assert.Same(exception, result);
    }
}
