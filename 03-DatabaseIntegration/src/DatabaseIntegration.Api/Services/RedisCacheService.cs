using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace DatabaseIntegration.Api.Services;

/// <summary>
/// Redis-based distributed cache with IMemoryCache fallback when Redis is unavailable.
/// Demonstrates Redis for caching and the fallback pattern.
/// </summary>
public class RedisCacheService : IRedisCacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<RedisCacheService> _logger;
    private bool _redisAvailable = true;

    public RedisCacheService(
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        ILogger<RedisCacheService> logger)
    {
        _distributedCache = distributedCache;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public bool IsRedisAvailable => _redisAvailable;

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        if (_redisAvailable)
        {
            try
            {
                var bytes = await _distributedCache.GetAsync(key, ct);
                if (bytes is null) return null;
                return JsonSerializer.Deserialize<T>(bytes);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis get failed, falling back to memory cache");
                _redisAvailable = false;
            }
        }

        return _memoryCache.Get<T>(key);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default) where T : class
    {
        var options = new DistributedCacheEntryOptions();
        if (expiry.HasValue) options.AbsoluteExpirationRelativeToNow = expiry;

        if (_redisAvailable)
        {
            try
            {
                var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
                await _distributedCache.SetAsync(key, bytes, options, ct);
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis set failed, falling back to memory cache");
                _redisAvailable = false;
            }
        }

        _memoryCache.Set(key, value, expiry ?? TimeSpan.FromMinutes(5));
        await Task.CompletedTask;
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        if (_redisAvailable)
        {
            try
            {
                await _distributedCache.RemoveAsync(key, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis remove failed");
                _redisAvailable = false;
            }
        }

        _memoryCache.Remove(key);
        await Task.CompletedTask;
    }
}
