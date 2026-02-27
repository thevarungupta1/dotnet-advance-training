using System.Collections.Concurrent;

namespace OpenAIIntegration.Api.Services;

/// <summary>
/// In-memory semantic search using embeddings and cosine similarity.
/// Documents are indexed with embeddings; queries are matched by vector similarity.
/// </summary>
public class SemanticSearchService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly ConcurrentBag<IndexedDocument> _documents = new();
    private bool _indexed;

    public SemanticSearchService(IEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    /// <summary>Demo documents for semantic search.</summary>
    private static readonly string[] DemoDocuments =
    [
        "To reset your password, go to Settings > Security > Password and click Reset. You'll receive an email with a link.",
        "Password recovery: Visit the login page and click 'Forgot password'. Enter your email to receive reset instructions.",
        "Contact support for account issues. Our team is available Monday to Friday, 9am-5pm EST.",
        "API rate limits: 100 requests per minute for free tier. Upgrade for higher limits.",
        "Getting started guide: Sign up, verify your email, and complete the onboarding wizard.",
        "Billing and subscription: Manage your plan under Account > Billing. Cancel anytime."
    ];

    public async Task EnsureIndexedAsync(CancellationToken ct = default)
    {
        if (_indexed || !_embeddingService.IsConfigured) return;

        var embeddings = await _embeddingService.GetEmbeddingsAsync(DemoDocuments, ct);
        for (var i = 0; i < DemoDocuments.Length; i++)
        {
            _documents.Add(new IndexedDocument(DemoDocuments[i], embeddings[i]));
        }
        _indexed = true;
    }

    public IReadOnlyList<string> GetDocuments()
    {
        return _documents.Select(d => d.Text).ToList();
    }

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(string query, int topK = 3, CancellationToken ct = default)
    {
        if (!_embeddingService.IsConfigured)
            throw new InvalidOperationException("Azure OpenAI is not configured. Set AzureOpenAI:Endpoint and ApiKey.");

        await EnsureIndexedAsync(ct);

        var queryEmbedding = await _embeddingService.GetEmbeddingAsync(query, ct);


        var results = _documents
            .Select(d => new SearchResult(d.Text, CosineSimilarity(queryEmbedding, d.Embedding)))
            .OrderByDescending(r => r.Score)
            .Take(topK)
            .ToList();

        return results;
    }

    private static float CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length != b.Length) return 0;
        float dot = 0, normA = 0, normB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        var denom = MathF.Sqrt(normA) * MathF.Sqrt(normB);
        return denom > 0 ? dot / denom : 0;
    }

    private record IndexedDocument(string Text, float[] Embedding);
}

public record SearchResult(string Text, float Score);
