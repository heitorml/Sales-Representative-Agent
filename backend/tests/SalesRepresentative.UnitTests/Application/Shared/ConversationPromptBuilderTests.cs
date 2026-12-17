using SalesRepresentative.Application.Shared;
using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.UnitTests.Application.Shared;

public class ConversationPromptBuilderTests
{
    [Fact]
    public void BuildPrompt_HistoricoVazio_DeveIncluirInstrucaoEConteudoDoUsuario()
    {
        var builder = new ConversationPromptBuilder("benefícios");

        var prompt = builder.BuildPrompt([], "Quero consultar meu saldo");

        Assert.Contains("Instruções do sistema", prompt);
        Assert.Contains("benefícios", prompt);
        Assert.Contains("USER:", prompt);
        Assert.Contains("Quero consultar meu saldo", prompt);
        Assert.Contains("ASSISTANT:", prompt);
        Assert.DoesNotContain("Conversation history:", prompt);
    }

    [Fact]
    public void BuildPrompt_HistoricoInformado_DeveIncluirPapeisEConteudos()
    {
        var builder = new ConversationPromptBuilder("atendimento");
        ChatTurn[] history =
        [
            new("user", "Olá"),
            new("assistant", "Como posso ajudar?")
        ];

        var prompt = builder.BuildPrompt(history, "Consultar entrega");

        Assert.Contains("Conversation history:", prompt);
        Assert.Contains("USER: Olá", prompt);
        Assert.Contains("ASSISTANT: Como posso ajudar?", prompt);
        Assert.Contains("Consultar entrega", prompt);
    }

    [Fact]
    public void BuildPrompt_HistoricoMaiorQueLimite_DeveManterSomenteTurnosMaisRecentes()
    {
        var builder = new ConversationPromptBuilder("atendimento", maxTurns: 2);
        ChatTurn[] history =
        [
            new("user", "antiga"),
            new("assistant", "resposta antiga"),
            new("user", "recente"),
            new("assistant", "resposta recente")
        ];

        var prompt = builder.BuildPrompt(history, "nova pergunta");

        Assert.DoesNotContain("antiga", prompt);
        Assert.DoesNotContain("resposta antiga", prompt);
        Assert.Contains("USER: recente", prompt);
        Assert.Contains("ASSISTANT: resposta recente", prompt);
    }

    [Fact]
    public void BuildPrompt_LimiteDeTurnosZero_DeveOmitirHistorico()
    {
        var builder = new ConversationPromptBuilder("atendimento", maxTurns: 0);
        ChatTurn[] history = [new("user", "não deve aparecer")];

        var prompt = builder.BuildPrompt(history, "nova pergunta");

        Assert.DoesNotContain("Conversation history:", prompt);
        Assert.DoesNotContain("não deve aparecer", prompt);
        Assert.Contains("nova pergunta", prompt);
    }
}
