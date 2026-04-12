using System;
using System.Threading;
using System.Threading.Tasks;

namespace HolidAI.Services.Offers.Application.Interfaces;

public interface IRedisService
{
    Task<string?> GetValueAsync(string key, CancellationToken cancellationToken);
    Task SetValueAsync(string key, string value, TimeSpan? expiry, CancellationToken cancellationToken);
    Task<byte[]?> GetBytesAsync(string key, CancellationToken cancellationToken);
    Task SetBytesAsync(string key, byte[] value, TimeSpan? expiry, CancellationToken cancellationToken);
    Task RemoveValueAsync(string key, CancellationToken cancellationToken);
}