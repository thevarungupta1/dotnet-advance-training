using System.Net.Http.Json;

namespace OpenAIIntegration.Api.Services;

/// <summary>
/// Generates embeddings using Azure OpenAI REST API.
/// Requires AzureOpenAI:Endpoint, ApiKey, EmbeddingDeployment in configuration.
/// </summary>
public class EmbeddingService : IEmbeddingService
{
    private readonly HttpClient? _httpClient;
    private readonly string? _deployment;

    public EmbeddingService(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        var endpoint = config["AzureOpenAI:Endpoint"]?.TrimEnd('/');
        var apiKey = config["AzureOpenAI:ApiKey"];
        _deployment = config["AzureOpenAI:EmbeddingDeployment"] ?? "text-embedding-3-small";

        if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey))
        {
            _httpClient = null;
            return;
        }

        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri($"{endpoint}/openai/deployments/{_deployment}/");
        _httpClient.DefaultRequestHeaders.Add("api-key", apiKey);
    }

    public bool IsConfigured => _httpClient is not null;

    public async Task<float[]> GetEmbeddingAsync(string text, CancellationToken ct = default)
    {
        if (_httpClient is null)
            throw new InvalidOperationException("Azure OpenAI is not configured. Set AzureOpenAI:Endpoint and ApiKey in User Secrets or appsettings.");

        var request = new { input = new[] { text } };
        var response = await _httpClient.PostAsJsonAsync("embeddings?api-version=2024-02-15-preview", request, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(ct);
        var embedding = json?.Data?[0].Embedding ?? [];
        return embedding;
    }

    public async Task<IReadOnlyList<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts, CancellationToken ct = default)
    {
        if (_httpClient is null)
            throw new InvalidOperationException("Azure OpenAI is not configured. Set AzureOpenAI:Endpoint and ApiKey in User Secrets or appsettings.");

        var list = texts.ToList();
        if (list.Count == 0) return [];

        var request = new { input = list };
        var response = await _httpClient.PostAsJsonAsync("embeddings?api-version=2024-02-15-preview", request, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(ct);
        return (json?.Data ?? []).Select(d => d.Embedding).ToList();
    }

    private class EmbeddingResponse
    {
        public EmbeddingItem[]? Data { get; set; }
    }

    private class EmbeddingItem
    {
        public float[] Embedding { get; set; } = [];
    }
}
