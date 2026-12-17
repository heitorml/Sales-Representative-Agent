//using System.Numerics;
//using System.Linq;
//using System.Collections.Generic;
//using Azure.AI.OpenAI;
//using OpenAI.Embeddings;
//using Microsoft.Extensions.AI;
//using ChatSystem.Api.Infrastructure.ExternalServices.AzureDevops;

//namespace ChatSystem.Api.Infrastructure;

//public record KnowledgeChunk(string Content, string SourcePath, string SourceUrl, ReadOnlyMemory<float> Embedding);

//public interface IKnowledgeBaseService
//{
//    Task SyncWikiAsync();
//    Task<List<KnowledgeChunk>> SearchAsync(string query, int topK = 3);
//}

//public class KnowledgeBaseService : IKnowledgeBaseService
//{
//    private readonly IAzureDevOpsService _azureDevOpsService;
//    private readonly AzureOpenAIClient _openAIClient;
//    private readonly IConfiguration _configuration;
//    private readonly ILogger<KnowledgeBaseService> _logger;
//    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
//    private readonly List<KnowledgeChunk> _vectorStore = new();

//    public KnowledgeBaseService(
//        IAzureDevOpsService azureDevOpsService,
//        AzureOpenAIClient openAIClient,
//        IConfiguration configuration,
//        ILogger<KnowledgeBaseService> logger)
//    {
//        _azureDevOpsService = azureDevOpsService;
//        _openAIClient = openAIClient;
//        _configuration = configuration;
//        _logger = logger;

//        // Initialize embedding generator from the client
//        _embeddingGenerator = _openAIClient.AsEmbeddingGenerator(_configuration["AzureOpenAI:EmbeddingDeployment"] ?? "text-embedding-3-small");
//    }

//    public async Task SyncWikiAsync()
//    {
//        _logger.LogInformation("Starting Wiki sync...");
//        var pages = await _azureDevOpsService.GetWikiPagesAsync();

//        if (!pages.Any()) return;

//        _vectorStore.Clear();

//        foreach (var page in pages)
//        {
//            var chunks = ChunkContent(page.Content);
//            foreach (var chunkText in chunks)
//            {
//                try
//                {
//                    var response = await _embeddingGenerator.GenerateAsync(chunkText);
//                    var embedding = response.First();
//                    _vectorStore.Add(new KnowledgeChunk(chunkText, page.Path, page.Url, embedding.Vector));
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error generating embedding for chunk in {Path}", page.Path);
//                }
//            }
//        }

//        _logger.LogInformation("Wiki sync completed. {Count} chunks indexed.", _vectorStore.Count);
//    }

//    public async Task<List<KnowledgeChunk>> SearchAsync(string query, int topK = 3)
//    {
//        if (!_vectorStore.Any()) return new List<KnowledgeChunk>();

//        var response = await _embeddingGenerator.GenerateAsync(query);
//        var queryVector = response.First().Vector;

//        return _vectorStore
//            .Select(chunk => new { Chunk = chunk, Similarity = CosineSimilarity(queryVector.Span, chunk.Embedding.Span) })
//            .OrderByDescending(x => x.Similarity)
//            .Take(topK)
//            .Select(x => x.Chunk)
//            .ToList();
//    }

//    private List<string> ChunkContent(string content, int maxChars = 1000)
//    {
//        // Simple chunking by length for now. In a real app, we'd use semantic or paragraph-based chunking.
//        var chunks = new List<string>();
//        if (string.IsNullOrEmpty(content)) return chunks;

//        for (int i = 0; i < content.Length; i += maxChars)
//        {
//            var length = Math.Min(maxChars, content.Length - i);
//            chunks.Add(content.Substring(i, length));
//        }
//        return chunks;
//    }

//    private float CosineSimilarity(ReadOnlySpan<float> v1, ReadOnlySpan<float> v2)
//    {
//        float dot = 0;
//        float mag1 = 0;
//        float mag2 = 0;
//        for (int i = 0; i < v1.Length; i++)
//        {
//            dot += v1[i] * v2[i];
//            mag1 += v1[i] * v1[i];
//            mag2 += v2[i] * v2[i];
//        }
//        return dot / (MathF.Sqrt(mag1) * MathF.Sqrt(mag2));
//    }
//}
