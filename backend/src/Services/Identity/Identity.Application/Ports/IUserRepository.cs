using HolidAI.Services.Identity.Domain.Entities;

namespace HolidAI.Services.Identity.Application.Ports;

public record UserFilter(long? Id = null, string? Email = null, int Skip = 0, int Take = 50);

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetAsync(UserFilter filter, CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<User> AddAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
