using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SalesRepresentative.Infrastructure.ExternalServices.AzureDevops;

public record WikiPage(
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("content")] string Content,
    [property: JsonPropertyName("url")] string Url,
    [property: JsonPropertyName("subPages")] List<WikiPage> SubPages
);

public interface IAzureDevOpsService
{
    Task<List<WikiPage>> GetWikiPagesAsync();
}

public class AzureDevOpsService : IAzureDevOpsService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AzureDevOpsService> _logger;

    public AzureDevOpsService(HttpClient httpClient, IConfiguration configuration, ILogger<AzureDevOpsService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<List<WikiPage>> GetWikiPagesAsync()
    {
        var org = _configuration["AzureDevOps:Organization"];
        var project = _configuration["AzureDevOps:Project"];
        var wikiId = _configuration["AzureDevOps:WikiId"];
        var pat = _configuration["AzureDevOps:PAT"];

        if (Validate(org, project, wikiId, pat))
        {
            _logger.LogWarning("Azure DevOps configuration is incomplete. Skipping Wiki sync.");
            return new List<WikiPage>();
        }

        var authHeader = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authHeader);

        try
        {
            return await FetchPagesRecursiveAsync(org, project, wikiId, "/");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Wiki pages from Azure DevOps.");
            return new List<WikiPage>();
        }
    }

    private static bool Validate(string? org, string? project, string? wikiId, string? pat)
    {
        return string.IsNullOrEmpty(org) || string.IsNullOrEmpty(project) || string.IsNullOrEmpty(wikiId) || string.IsNullOrEmpty(pat);
    }

    private async Task<List<WikiPage>> FetchPagesRecursiveAsync(string org, string project, string wikiId, string path)
    {
        var url = $"https://dev.azure.com/{org}/{project}/_apis/wiki/wikis/{wikiId}/pages?path={path}&includeContent=true&api-version=7.1";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to fetch page {Path}. Status: {Status}", path, response.StatusCode);
            return new List<WikiPage>();
        }

        var content = await response.Content.ReadAsStringAsync();
        var page = JsonSerializer.Deserialize<WikiPageResponse>(content);

        if (page == null) return new List<WikiPage>();

        var result = new List<WikiPage>();

        // Add current page if it's not the root or if it has content
        if (!string.IsNullOrEmpty(page.Content))
        {
            result.Add(new WikiPage(page.Path, page.Content, page.RemoteUrl, new List<WikiPage>()));
        }

        // Fetch subpages recursively
        if (page.SubPages != null)
        {
            foreach (var subPage in page.SubPages)
            {
                var subPageResults = await FetchPagesRecursiveAsync(org, project, wikiId, subPage.Path);
                result.AddRange(subPageResults);
            }
        }

        return result;
    }

    private class WikiPageResponse
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
        [JsonPropertyName("content")] public string Content { get; set; } = string.Empty;
        [JsonPropertyName("url")] public string RemoteUrl { get; set; } = string.Empty;
        [JsonPropertyName("subPages")] public List<WikiSubPageResponse>? SubPages { get; set; }
    }

    private class WikiSubPageResponse
    {
        [JsonPropertyName("path")] public string Path { get; set; } = string.Empty;
    }
}
