using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Application.Offers;
using StackExchange.Redis;

namespace HolidAI.Services.Offers.Infrastructure.Services.Redis;

public sealed class RedisOffersListCacheInvalidator(IConnectionMultiplexer multiplexer) : IOffersListCacheInvalidator
{
    public async Task InvalidateAsync(CancellationToken cancellationToken)
    {
        var db = multiplexer.GetDatabase();
        var pattern = OffersListCacheKeys.ListKeyPrefix + "*";

        foreach (var endpoint in multiplexer.GetEndPoints())
        {
            var server = multiplexer.GetServer(endpoint);
            if (!server.IsConnected || server.IsReplica)
                continue;

            await foreach (var key in server.KeysAsync(db.Database, pattern: pattern).WithCancellation(cancellationToken))
                await db.KeyDeleteAsync(key).ConfigureAwait(false);
        }
    }
}
