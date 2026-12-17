using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Application.Shared
{
    /// <summary>
    /// Abstração para armazenar e recuperar o histórico de conversas (threads).
    /// </summary>
    public interface IConversationStore
    {
        Task<string> GetOrCreateThreadIdAsync(string userId, string subject, CancellationToken cancellationToken = default);
        Task AddMessageAsync(string threadId, ChatTurn turn, CancellationToken cancellationToken = default);
        Task<IList<ChatTurn>> GetHistoryAsync(string threadId, CancellationToken cancellationToken = default);
    }
}
