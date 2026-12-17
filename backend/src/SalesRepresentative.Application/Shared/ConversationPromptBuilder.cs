using SalesRepresentative.Domain.Entities;
using System.Text;

namespace SalesRepresentative.Application.Shared;

public class ConversationPromptBuilder
{
    private readonly string _systemInstructions;
    private readonly int _maxTurns;

    public ConversationPromptBuilder(string subject, int maxTurns = 10)
    {
        _systemInstructions = $"Instruções do sistema: Responda como assistente de atendimento especialista em {subject}, seja claro e objetivo.";
        _maxTurns = maxTurns;
    }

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

    private IList<ChatTurn> TrimHistory(IList<ChatTurn> history)
    {
        if (history == null || history.Count == 0) return new List<ChatTurn>();
        var skip = Math.Max(0, history.Count - _maxTurns);
        return history.Skip(skip).ToList();
    }
}
