using SalesRepresentative.Application.Shared;
using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.UnitTests.Application.Shared;

public class InMemoryConversationStoreTests
{
    [Fact]
    public async Task GetOrCreateThreadIdAsync_MesmoUsuarioESunto_DeveRetornarMesmoId()
    {
        var store = new InMemoryConversationStore();

        var firstId = await store.GetOrCreateThreadIdAsync("user-1", "orders");
        var secondId = await store.GetOrCreateThreadIdAsync("user-1", "orders");

        Assert.Equal(firstId, secondId);
        Assert.Equal(32, firstId.Length);
    }

    [Fact]
    public async Task GetOrCreateThreadIdAsync_UsuariosOuAssuntosDiferentes_DeveCriarIdsDiferentes()
    {
        var store = new InMemoryConversationStore();

        var firstId = await store.GetOrCreateThreadIdAsync("user-1", "orders");
        var differentUserId = await store.GetOrCreateThreadIdAsync("user-2", "orders");
        var differentSubjectId = await store.GetOrCreateThreadIdAsync("user-1", "finance");

        Assert.NotEqual(firstId, differentUserId);
        Assert.NotEqual(firstId, differentSubjectId);
    }

    [Fact]
    public async Task AddMessageAsync_ThreadExiste_DeveIncluirMensagemNoHistorico()
    {
        var store = new InMemoryConversationStore();
        var threadId = await store.GetOrCreateThreadIdAsync("user-1", "orders");
        var turn = new ChatTurn("user", "Consultar meu cartão");

        await store.AddMessageAsync(threadId, turn);
        var history = await store.GetHistoryAsync(threadId);

        Assert.Collection(history, item => Assert.Equal(turn, item));
    }

    [Fact]
    public async Task GetHistoryAsync_ThreadDesconhecida_DeveRetornarHistoricoVazio()
    {
        var store = new InMemoryConversationStore();

        var history = await store.GetHistoryAsync("unknown-thread");

        Assert.Empty(history);
    }

    [Fact]
    public async Task GetHistoryAsync_ThreadExiste_DeveRetornarCopiaDoHistorico()
    {
        var store = new InMemoryConversationStore();
        var threadId = await store.GetOrCreateThreadIdAsync("user-1", "orders");
        await store.AddMessageAsync(threadId, new ChatTurn("user", "mensagem original"));

        var history = await store.GetHistoryAsync(threadId);
        history.Add(new ChatTurn("assistant", "alteração local"));
        var subsequentHistory = await store.GetHistoryAsync(threadId);

        Assert.Single(subsequentHistory);
        Assert.Equal("mensagem original", subsequentHistory[0].Text);
    }

    [Fact]
    public async Task AddMessageAsync_ThreadDesconhecida_DeveManterHistoricoVazio()
    {
        var store = new InMemoryConversationStore();

        await store.AddMessageAsync("unknown-thread", new ChatTurn("user", "mensagem"));
        var history = await store.GetHistoryAsync("unknown-thread");

        Assert.Empty(history);
    }
}
