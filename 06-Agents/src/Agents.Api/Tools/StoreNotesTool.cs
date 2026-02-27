using Agents.Api.Services;

namespace Agents.Api.Tools;

/// <summary>
/// Demo tool: stores text in agent memory for later retrieval.
/// Demonstrates "store for reuse" pattern.
/// </summary>
public class StoreNotesTool
{
    public const string Name = "store_notes";

    private readonly AgentMemory _memory;

    public StoreNotesTool(AgentMemory memory) => _memory = memory;

    public async Task<string> ExecuteAsync(string content, string? key = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(content))
            return "Error: content is required";

        var k = key ?? $"note_{DateTime.UtcNow:yyyyMMddHHmmss}";
        await _memory.StoreAsync(k, content, ct);
        return $"Stored in notes as '{k}': {content}";
    }
}
