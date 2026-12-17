using Microsoft.Extensions.Logging;
using Moq;
using SalesRepresentative.Application.Tools;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService;
using SalesRepresentative.Infrastructure.InternalServices.ReemissaoService.Reemissao;

namespace SalesRepresentative.UnitTests.Application.Tools;

public class ReemissaoToolTests
{
    [Fact]
    public async Task SolicitarReemissaoCartao_ServicoRetornaConfirmacao_DeveMapearDadosERetornarConfirmacao()
    {
        const string cpf = "12345678900";
        const string matricula = "MAT123";
        const string nome = "Maria Silva";
        const string dataNascimento = "1990-01-02";
        const string motivo = "Perda";
        const string expected = "Solicitação registrada";
        SolicitacaoReemissao? sentRequest = null;
        var service = new Mock<IReemissaoService>();
        service.Setup(x => x.SolicitarReemissao(It.IsAny<SolicitacaoReemissao>()))
            .Callback<SolicitacaoReemissao>(request => sentRequest = request)
            .ReturnsAsync(expected);
        var tool = new ReemissaoTool(service.Object, Mock.Of<ILogger<ReemissaoTool>>());

        var result = await tool.SolicitarReemissaoCartao(cpf, matricula, nome, dataNascimento, motivo);

        Assert.Equal(expected, result);
        Assert.NotNull(sentRequest);
        Assert.Equal(cpf, sentRequest.Cpf);
        Assert.Equal(matricula, sentRequest.Matricula);
        Assert.Equal(nome, sentRequest.Nome);
        Assert.Equal(dataNascimento, sentRequest.DataNascimento);
        Assert.Equal(motivo, sentRequest.Motivo);
        service.Verify(x => x.SolicitarReemissao(It.IsAny<SolicitacaoReemissao>()), Times.Once);
    }

    [Fact]
    public async Task SolicitarReemissaoCartao_ServicoLancaExcecao_DevePropagarExcecao()
    {
        var exception = new InvalidOperationException("Falha na solicitação");
        var service = new Mock<IReemissaoService>();
        service.Setup(x => x.SolicitarReemissao(It.IsAny<SolicitacaoReemissao>())).ThrowsAsync(exception);
        var tool = new ReemissaoTool(service.Object, Mock.Of<ILogger<ReemissaoTool>>());

        var result = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            tool.SolicitarReemissaoCartao("12345678900", "MAT123", "Maria Silva", "1990-01-02", "Perda"));

        Assert.Same(exception, result);
    }
}
