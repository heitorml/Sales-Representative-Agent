using Azure.AI.OpenAI;
using ChatSystem.Api.Domain;
using ChatSystem.Api.Features.Messages.SendMessage;
using ChatSystem.Api.Features.Messages.Shared;
using ChatSystem.Api.Infrastructure;
using ChatSystem.Api.Shared;
using Eva.Application.Agents.Eva;
using MassTransit;
using Microsoft.Extensions.AI;

namespace ChatSystem.Api.Features.Messages.Consumers;

public class MessageSentConsumer : IConsumer<MessageSentEvent>
{
    private readonly IMessageRepository _repository;
    private readonly AzureOpenAIClient _azureOpenAIClient;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly IConfiguration _configuration;
    private readonly IConversationStore _conversation;
    private readonly ILogger<MessageSentConsumer> _logger;
    private readonly int _maxTurns = 10;

    public MessageSentConsumer(
        IMessageRepository repository,
        AzureOpenAIClient azureOpenAIClient,
        IServiceScopeFactory serviceScopeFactory,
        IConfiguration configuration,
        IConversationStore conversation,
        ILogger<MessageSentConsumer> logger)
    {
        _repository = repository;
        _azureOpenAIClient = azureOpenAIClient;
        _serviceScopeFactory = serviceScopeFactory;
        _configuration = configuration;
        _conversation = conversation;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<MessageSentEvent> context)
    {
        _logger.LogInformation("Message received: {@Message}", context.Message);

        await Task.Delay(1000);

        var userId = context.Message.UserId;
        var subject = context.Message.Subject;
        var userContent = context.Message.Content?.ToString() ?? "";

        // 1. Get or create history thread
        var threadId = await _conversation.GetOrCreateThreadIdAsync(userId, subject, context.CancellationToken);

        // 2. Load existing history
        var history = await _conversation.GetHistoryAsync(threadId, context.CancellationToken);

        // 3. Build optimized prompt
        var promptBuilder = new ConversationPromptBuilder(subject, _maxTurns);
        var prompt = promptBuilder.BuildPrompt(history, userContent);

        // 4. Save user message to history
        await _conversation.AddMessageAsync(threadId, new ChatTurn("user", userContent), context.CancellationToken);

        // 5. Run Agent
        var agentEva = EvaAgent.AddAgentEva(_azureOpenAIClient, _serviceScopeFactory, _configuration);
        var response = await agentEva.RunAsync(prompt);

        // 6. Extract result
        var assistantResponse = response.Messages
            .Where(c => c.Role == ChatRole.Assistant && !string.IsNullOrEmpty(c.Text))
            .Select(x => x.Text)
            .FirstOrDefault() ?? "";

        // 7. Process response and persist bot message
        await ProcessAndPersistReply(userId, subject, assistantResponse);

        // 8. Add assistant reply back to history
        await _conversation.AddMessageAsync(threadId, new ChatTurn("assistant", assistantResponse), context.CancellationToken);
    }

    private async Task ProcessAndPersistReply(string userId, string subject, string assistantResponse)
    {
        string type = "text";
        object content = assistantResponse;

        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(assistantResponse);
            if (doc.RootElement.TryGetProperty("type", out var typeProp) &&
                doc.RootElement.TryGetProperty("content", out var contentProp))
            {
                type = typeProp.GetString() ?? "text";
                if (contentProp.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    content = System.Text.Json.JsonSerializer.Deserialize<object>(contentProp.GetRawText())!;
                }
                else
                {
                    content = contentProp.GetString() ?? "";
                }
            }
        }
        catch
        {
            _logger.LogWarning("AI response was not a valid JSON: {Result}", assistantResponse);
        }

        var botMessage = new Message
        {
            UserId = userId,
            Subject = subject,
            Type = type,
            Content = content,
            IsUser = false,
            Timestamp = DateTime.UtcNow
        };

        _repository.Add(botMessage);
        _logger.LogInformation("Bot replied: {@Reply}", botMessage);
    }
}
