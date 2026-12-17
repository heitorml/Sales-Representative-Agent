using SalesRepresentative.Domain.Entities;
using System.Collections.Concurrent;

namespace SalesRepresentative.Application.Shared
{
    /// <summary>Armazena em memória os identificadores e históricos das conversas.</summary>
    /// <remarks>Os identificadores são reutilizados por usuário e assunto; cada leitura do histórico retorna uma cópia da lista armazenada.</remarks>
    public class InMemoryConversationStore : IConversationStore
    {
        // ThreadId mapped by "UserId_Subject"
        private readonly ConcurrentDictionary<string, string> _userThreads = new();

        // History mapped by ThreadId
        private readonly ConcurrentDictionary<string, List<ChatTurn>> _histories = new();

        /// <inheritdoc/>
        public Task<string> GetOrCreateThreadIdAsync(string userId, string subject, CancellationToken cancellationToken = default)
        {
            var key = $"{userId}_{subject}";
            var threadId = _userThreads.GetOrAdd(key, _ => Guid.NewGuid().ToString("N"));

            _histories.TryAdd(threadId, new List<ChatTurn>());

            return Task.FromResult(threadId);
        }

        /// <inheritdoc/>
        public Task AddMessageAsync(string threadId, ChatTurn turn, CancellationToken cancellationToken = default)
        {
            if (_histories.TryGetValue(threadId, out var history))
            {
                lock (history)
                {
                    history.Add(turn);
                }
            }
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task<IList<ChatTurn>> GetHistoryAsync(string threadId, CancellationToken cancellationToken = default)
        {
            if (_histories.TryGetValue(threadId, out var history))
            {
                lock (history)
                {
                    return Task.FromResult((IList<ChatTurn>)history.ToList());
                }
            }

            return Task.FromResult((IList<ChatTurn>)new List<ChatTurn>());
        }
    }
}
