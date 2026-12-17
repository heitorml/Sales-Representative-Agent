using SalesRepresentative.Domain.Entities;
using System.Text;

namespace SalesRepresentative.Application.Shared;

/// <summary>Combina instruções, histórico recente e nova mensagem em um prompt para o agente.</summary>
public class ConversationPromptBuilder
{
    private readonly string _systemInstructions;
    private readonly int _maxTurns;

    /// <summary>Inicializa uma nova instância da classe <see cref="ConversationPromptBuilder"/>.</summary>
    /// <param name="subject">O assunto usado para especializar as instruções do sistema.</param>
    /// <param name="maxTurns">A quantidade máxima de mensagens recentes incluídas no histórico.</param>
    public ConversationPromptBuilder(string subject, int maxTurns = 10)
    {
        _systemInstructions = $"Instruções do sistema: Responda como assistente de atendimento especialista em {subject}, seja claro e objetivo.";
        _maxTurns = maxTurns;
    }

    /// <summary>Gera um prompt com instruções do sistema, histórico limitado e a nova mensagem do usuário.</summary>
    /// <param name="history">O histórico da conversa a ser incluído antes da nova mensagem.</param>
    /// <param name="newUserContent">O conteúdo da mensagem atual do usuário.</param>
    /// <returns>O prompt formatado para envio ao agente.</returns>
    public string BuildPrompt(IList<ChatTurn> history, string newUserContent)
    {
        var sb = new StringBuilder();
        sb.AppendLine(_systemInstructions);

        var trimmedHistory = TrimHistory(history);

        if (trimmedHistory.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Conversation history:");
            foreach (var turn in trimmedHistory)
            {
                sb.AppendLine($"{turn.Role.ToUpper()}: {turn.Text}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("USER:");
        sb.AppendLine(newUserContent);
        sb.AppendLine("ASSISTANT:");

        return sb.ToString();
    }

    /// <summary>Seleciona os turnos mais recentes respeitando o limite configurado.</summary>
    /// <param name="history">O histórico completo da conversa.</param>
    /// <returns>Os turnos que serão incluídos no prompt.</returns>
    private IList<ChatTurn> TrimHistory(IList<ChatTurn> history)
    {
        if (history == null || history.Count == 0) return new List<ChatTurn>();
        var skip = Math.Max(0, history.Count - _maxTurns);
        return history.Skip(skip).ToList();
    }
}
