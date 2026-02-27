using System.Net.Http.Json;
using System.Text.Json;

namespace OpenAIIntegration.Api.Endpoints;

/// <summary>
/// Chat completion endpoint demonstrating prompt engineering.
/// Uses Azure OpenAI REST API with system message for role/context.
/// </summary>
public static class ChatEndpoints
{
    public static void MapChatEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/chat").WithTags("Chat / Prompt Engineering");

        g.MapPost("/", async (ChatRequest request, IConfiguration config, IHttpClientFactory factory, CancellationToken ct) =>
        {
            var endpoint = config["AzureOpenAI:Endpoint"]?.TrimEnd('/');
            var apiKey = config["AzureOpenAI:ApiKey"];
            var deployment = config["AzureOpenAI:ChatDeployment"] ?? "gpt-4o-mini";

            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey))
                return Results.BadRequest(new { error = "Azure OpenAI not configured.", setup = "Set AzureOpenAI:Endpoint and ApiKey in User Secrets." });

            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Add("api-key", apiKey);

            // Prompt engineering: system message sets role and behavior
            var systemPrompt = request.SystemPrompt ?? "You are a helpful assistant. Be concise and accurate.";
            var messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = request.Message ?? "Hello" }
            };

            var body = new
            {
                messages,
                max_tokens = 500
            };

            var url = $"{endpoint}/openai/deployments/{deployment}/chat/completions?api-version=2024-02-15-preview";
            var response = await client.PostAsJsonAsync(url, body, ct);

            if (!response.IsSuccessStatusCode)
                return Results.BadRequest(new { error = await response.Content.ReadAsStringAsync(ct) });

            var json = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>(ct);
            var text = json?.Choices?[0].Message?.Content ?? "";

            return Results.Ok(new ChatResponse(text));
        })
        .WithName("Chat")
        .Produces<ChatResponse>(200)
        .Produces(400);
    }
}

public record ChatRequest(string? Message, string? SystemPrompt);

public record ChatResponse(string Content);

internal class ChatCompletionResponse
{
    public ChatChoice[]? Choices { get; set; }
}

internal class ChatChoice
{
    public ChatMessagePart? Message { get; set; }
}

internal class ChatMessagePart
{
    public string? Content { get; set; }
}
