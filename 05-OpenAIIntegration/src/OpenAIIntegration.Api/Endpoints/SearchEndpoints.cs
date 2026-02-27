using OpenAIIntegration.Api.Services;

namespace OpenAIIntegration.Api.Endpoints;

public static class SearchEndpoints
{
    public static void MapSearchEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/search").WithTags("Semantic Search");

        g.MapGet("/documents", (SemanticSearchService search) =>
        {
            var docs = search.GetDocuments();
            return docs.Count > 0
                ? Results.Ok(docs)
                : Results.Ok(new { message = "No documents indexed. Configure Azure OpenAI and call POST /api/search/semantic to trigger indexing.", documents = Array.Empty<string>() });
        })
        .WithName("GetDocuments");

        g.MapPost("/semantic", async (SemanticSearchRequest request, SemanticSearchService search, CancellationToken ct) =>
        {
            try
            {
                var results = await search.SearchAsync(request.Query ?? "", request.TopK ?? 3, ct);
                return Results.Ok(new SemanticSearchResponse(results));
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message, setup = "Set AzureOpenAI:Endpoint and ApiKey in User Secrets." });
            }
        })
        .WithName("SemanticSearch")
        .Produces<SemanticSearchResponse>(200)
        .Produces(400);
    }
}

public record SemanticSearchRequest(string? Query, int? TopK);

public record SemanticSearchResponse(IReadOnlyList<SearchResult> Results);
