using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace HolidAI.Services.Offers.API.HealthChecks;

/// <summary>
/// Ping do Redis przez istniejący multiplexer (ten sam co w aplikacji).
/// </summary>
public sealed class RedisHealthCheck(IConnectionMultiplexer multiplexer) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await multiplexer.GetDatabase().PingAsync().ConfigureAwait(false);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }
}
