using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Zedly.Api.Shared.Services;

namespace Zedly.Api.Infrastructure.Caching;

internal sealed class RedisCacheService(IDistributedCache distributedCache)
    : ICacheService
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromHours(24);

    public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null)
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(value);
        await distributedCache.SetAsync(key, data,
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl ?? DefaultTtl });
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var data = await distributedCache.GetAsync(key);

        return data is null
            ? default
            : JsonSerializer.Deserialize<T>(data);
    }

    public async Task RemoveAsync(string key)
        => await distributedCache.RemoveAsync(key);
}