using System.Text.Json;
using Agents.Api.Tools;

namespace Agents.Api.Services;

/// <summary>
/// Orchestrates the agent workflow: Planner (LLM) → Executor (tools) → Memory.
/// Runs the loop until the LLM returns a final response (no more tool calls).
/// </summary>
public class AgentService
{
    private readonly OpenAIClientService _openAi;
    private readonly StoreNotesTool _storeNotes;
    private readonly AgentMemory _memory;

    public AgentService(OpenAIClientService openAi, StoreNotesTool storeNotes, AgentMemory memory)
    {
        _openAi = openAi;
        _storeNotes = storeNotes;
        _memory = memory;
    }

    public async Task<AgentRunResult> RunAsync(string userMessage, CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new ChatMessage { Role = "system", Content = "You are a helpful assistant with access to tools. Use them when needed. Be concise." },
            new ChatMessage { Role = "user", Content = userMessage }
        };

        var tools = OpenAIClientService.GetToolDefinitions();
        var steps = new List<string>();
        var maxIterations = 10;

        for (var i = 0; i < maxIterations; i++)
        {
            var response = await _openAi.SendAsync(messages, tools, ct);

            if (response.ToolCalls is { Length: > 0 })
            {
                messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = response.Content,
                    ToolCalls = response.ToolCalls
                });

                foreach (var tc in response.ToolCalls)
                {
                    var result = await ExecuteToolAsync(tc, ct);
                    steps.Add($"{tc.Name}({tc.Arguments}) → {result}");

                    messages.Add(new ChatMessage
                    {
                        Role = "tool",
                        Content = result,
                        ToolCallId = tc.Id,
                        Name = tc.Name
                    });
                }
            }
            else
            {
                return new AgentRunResult(response.Content ?? "", steps);
            }
        }

        return new AgentRunResult("Max iterations reached.", steps);
    }

    private async Task<string> ExecuteToolAsync(ToolCall tc, CancellationToken ct)
    {
        switch (tc.Name)
        {
            case GetWeatherTool.Name:
                var w = JsonSerializer.Deserialize<JsonElement>(tc.Arguments);
                var city = w.TryGetProperty("city", out var c) ? c.GetString() ?? "" : "";
                return GetWeatherTool.Execute(city);

            case SearchTool.Name:
                var s = JsonSerializer.Deserialize<JsonElement>(tc.Arguments);
                var query = s.TryGetProperty("query", out var q) ? q.GetString() ?? "" : "";
                return SearchTool.Execute(query);

            case StoreNotesTool.Name:
                var n = JsonSerializer.Deserialize<JsonElement>(tc.Arguments);
                var content = n.TryGetProperty("content", out var c2) ? c2.GetString() ?? "" : "";
                var key = n.TryGetProperty("key", out var k) ? k.GetString() : null;
                return await _storeNotes.ExecuteAsync(content, key, ct);

            case "get_notes":
                var all = await _memory.GetAllAsync(ct);
                return all.Count > 0
                    ? string.Join("\n", all.Select(kv => $"{kv.Key}: {kv.Value}"))
                    : "No notes stored yet.";

            default:
                return $"Unknown tool: {tc.Name}";
        }
    }
}

public record AgentRunResult(string Response, IReadOnlyList<string> Steps);
