using System;
using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Interfaces;
using StackExchange.Redis;

namespace HolidAI.Services.Offers.Infrastructure.Services.Redis;

public class RedisService(IConnectionMultiplexer multiplexer) : IRedisService
{
    private readonly IDatabase redisDb = multiplexer.GetDatabase();

    public async Task<string?> GetValueAsync(string key, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var data = await redisDb.StringGetAsync(key).ConfigureAwait(false);
        return data.HasValue ? data.ToString() : null;
    }

    public async Task SetValueAsync(string key, string value, TimeSpan? expiry, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await redisDb.StringSetAsync(key, value, expiry).ConfigureAwait(false);
    }

    public async Task<byte[]?> GetBytesAsync(string key, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var data = await redisDb.StringGetAsync(key).ConfigureAwait(false);
        if (!data.HasValue)
            return null;
        return (byte[]?)data;
    }

    public async Task SetBytesAsync(string key, byte[] value, TimeSpan? expiry, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await redisDb.StringSetAsync(key, value, expiry).ConfigureAwait(false);
    }

    public async Task RemoveValueAsync(string key, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await redisDb.KeyDeleteAsync(key).ConfigureAwait(false);
    }
}