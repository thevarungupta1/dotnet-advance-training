using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Agents.Api.Tools;

namespace Agents.Api.Services;

/// <summary>
/// Calls Azure OpenAI chat completions with tool/function support.
/// Handles the planner step: LLM decides which tools to call.
/// </summary>
public class OpenAIClientService
{
    private readonly HttpClient _httpClient;
    private readonly string _deployment;

    public OpenAIClientService(IConfiguration config, IHttpClientFactory factory)
    {
        var endpoint = config["AzureOpenAI:Endpoint"]?.TrimEnd('/');
        var apiKey = config["AzureOpenAI:ApiKey"];
        _deployment = config["AzureOpenAI:ChatDeployment"] ?? "gpt-4o-mini";

        if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey))
        {
            _httpClient = null!;
            return;
        }

        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri($"{endpoint}/openai/deployments/{_deployment}/");
        _httpClient.DefaultRequestHeaders.Add("api-key", apiKey);
    }

    private bool IsConfigured => _httpClient is not null;

    public async Task<ChatResponse> SendAsync(IReadOnlyList<ChatMessage> messages, IReadOnlyList<object> tools, CancellationToken ct = default)
    {
        if (!IsConfigured)
            throw new InvalidOperationException("Azure OpenAI not configured. Set AzureOpenAI:Endpoint and ApiKey in User Secrets.");

        var messageDtos = messages.Select(m =>
        {
            var dto = new Dictionary<string, object?> { ["role"] = m.Role };
            if (!string.IsNullOrEmpty(m.Content)) dto["content"] = m.Content;
            if (m.ToolCalls is { Length: > 0 })
                dto["tool_calls"] = m.ToolCalls.Select(t => new { id = t.Id, type = "function", function = new { name = t.Name, arguments = t.Arguments } });
            if (!string.IsNullOrEmpty(m.ToolCallId)) dto["tool_call_id"] = m.ToolCallId;
            if (!string.IsNullOrEmpty(m.Name)) dto["name"] = m.Name;
            return dto;
        }).ToList();

        var body = new Dictionary<string, object>
        {
            ["messages"] = messageDtos,
            ["tools"] = tools,
            ["tool_choice"] = "auto",
            ["max_tokens"] = 1000
        };

        var url = "chat/completions?api-version=2024-02-15-preview";
        var response = await _httpClient.PostAsJsonAsync(url, body, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<ChatCompletionResponse>(ct);
        var choice = json?.Choices?[0];

        if (choice?.Message?.ToolCalls?.Length > 0)
        {
            return new ChatResponse
            {
                Role = "assistant",
                Content = choice.Message.Content,
                ToolCalls = choice.Message.ToolCalls.Select(tc => new ToolCall
                {
                    Id = tc.Id,
                    Name = tc.Function?.Name ?? "",
                    Arguments = tc.Function?.Arguments ?? "{}"
                }).ToArray()
            };
        }

        return new ChatResponse
        {
            Role = "assistant",
            Content = choice?.Message?.Content ?? ""
        };
    }

    public static object[] GetToolDefinitions()
    {
        return
        [
            new
            {
                type = "function",
                function = new
                {
                    name = GetWeatherTool.Name,
                    description = "Get current weather for a city. Use when user asks about weather.",
                    parameters = new
                    {
                        type = "object",
                        properties = new { city = new { type = "string", description = "City name" } },
                        required = new[] { "city" }
                    }
                }
            },
            new
            {
                type = "function",
                function = new
                {
                    name = SearchTool.Name,
                    description = "Search internal documents for information. Use for FAQs, support, API docs.",
                    parameters = new
                    {
                        type = "object",
                        properties = new { query = new { type = "string", description = "Search query" } },
                        required = new[] { "query" }
                    }
                }
            },
            new
            {
                type = "function",
                function = new
                {
                    name = StoreNotesTool.Name,
                    description = "Store text in user's notes for later retrieval. Use when user wants to save or remember something.",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            content = new { type = "string", description = "Content to store" },
                            key = new { type = "string", description = "Optional key for this note" }
                        },
                        required = new[] { "content" }
                    }
                }
            },
            new
            {
                type = "function",
                function = new
                {
                    name = "get_notes",
                    description = "Retrieve all stored notes. Use when user asks what they saved or what's in their notes.",
                    parameters = new { type = "object", properties = new { } }
                }
            }
        ];
    }
}

public class ChatMessage
{
    public string Role { get; set; } = "";
    public string? Content { get; set; }
    public ToolCall[]? ToolCalls { get; set; }
    public string? ToolCallId { get; set; }
    public string? Name { get; set; }
}

public class ToolCall
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Arguments { get; set; } = "{}";
}

public class ChatResponse
{
    public string Role { get; set; } = "";
    public string? Content { get; set; }
    public ToolCall[]? ToolCalls { get; set; }
}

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
    public ToolCallPart[]? ToolCalls { get; set; }
}

internal class ToolCallPart
{
    public string? Id { get; set; }
    public string? Type { get; set; }
    public FunctionPart? Function { get; set; }
}

internal class FunctionPart
{
    public string? Name { get; set; }
    public string? Arguments { get; set; }
}
