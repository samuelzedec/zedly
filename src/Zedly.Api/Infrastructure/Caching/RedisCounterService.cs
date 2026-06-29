using Microsoft.Extensions.Options;
using StackExchange.Redis;
using Zedly.Api.Shared.Options;
using Zedly.Api.Shared.Services;

namespace Zedly.Api.Infrastructure.Caching;

internal sealed class RedisCounterService(
    IOptions<ShortcodeCounter> options,
    IConnectionMultiplexer connectionMultiplexer)
    : IShortcodeCounterService
{
    private readonly ShortcodeCounter _shortcodeCounter = options.Value;

    public async Task<long> IncrementAsync()
    {
        var database = connectionMultiplexer.GetDatabase();

        await database.StringSetAsync(
            key: _shortcodeCounter.RedisKey,
            value: _shortcodeCounter.InitialValue,
            when: When.NotExists);

        return await database.StringIncrementAsync(_shortcodeCounter.RedisKey);
    }
}