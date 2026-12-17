using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Application.Shared
{
    /// <summary>
    /// Abstração para armazenar e recuperar o histórico de conversas (threads).
    /// </summary>
    public interface IConversationStore
    {
        /// <summary>Obtém o identificador da conversa ou cria um para a combinação de usuário e assunto.</summary>
        /// <param name="userId">O identificador do usuário da conversa.</param>
        /// <param name="subject">O assunto associado à conversa.</param>
        /// <param name="cancellationToken">O token que permite cancelar a operação.</param>
        /// <returns>O identificador da conversa.</returns>
        Task<string> GetOrCreateThreadIdAsync(string userId, string subject, CancellationToken cancellationToken = default);

        /// <summary>Adiciona uma mensagem ao histórico da conversa identificada.</summary>
        /// <param name="threadId">O identificador da conversa que receberá a mensagem.</param>
        /// <param name="turn">A mensagem a ser adicionada ao histórico.</param>
        /// <param name="cancellationToken">O token que permite cancelar a operação.</param>
        Task AddMessageAsync(string threadId, ChatTurn turn, CancellationToken cancellationToken = default);

        /// <summary>Obtém as mensagens armazenadas para uma conversa.</summary>
        /// <param name="threadId">O identificador da conversa consultada.</param>
        /// <param name="cancellationToken">O token que permite cancelar a operação.</param>
        /// <returns>As mensagens da conversa; uma lista vazia quando o identificador não existe.</returns>
        Task<IList<ChatTurn>> GetHistoryAsync(string threadId, CancellationToken cancellationToken = default);
    }
}
