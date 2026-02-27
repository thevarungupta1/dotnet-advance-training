using System.Collections.Concurrent;

namespace Agents.Api.Services;

/// <summary>
/// In-memory store for agent results. Enables "store for reuse" pattern.
/// In production, use persistent storage (Redis, DB).
/// </summary>
public class AgentMemory
{
    private readonly ConcurrentDictionary<string, string> _store = new();

    public Task StoreAsync(string key, string value, CancellationToken ct = default)
    {
        _store[key] = value;
        return Task.CompletedTask;
    }

    public Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        return Task.FromResult(_store.TryGetValue(key, out var v) ? v : null);
    }

    public Task<IReadOnlyDictionary<string, string>> GetAllAsync(CancellationToken ct = default)
    {
        return Task.FromResult<IReadOnlyDictionary<string, string>>(
            new Dictionary<string, string>(_store));
    }

    public Task ClearAsync(CancellationToken ct = default)
    {
        _store.Clear();
        return Task.CompletedTask;
    }
}
