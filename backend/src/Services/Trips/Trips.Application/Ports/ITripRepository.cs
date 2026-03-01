using HolidAI.Services.Trips.Domain.Entities;

namespace HolidAI.Services.Trips.Application.Ports;

public record TripFilter(
    long? Id = null,
    DateTimeOffset? DepartureFrom = null,
    DateTimeOffset? DepartureTo = null,
    bool? PassportRequired = null,
    int Skip = 0,
    int Take = 50);

public interface ITripRepository
{
    Task<IReadOnlyList<Trip>> GetAsync(TripFilter filter, CancellationToken cancellationToken = default);
    Task<Trip?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<Trip> AddAsync(Trip trip, CancellationToken cancellationToken = default);
    Task UpdateAsync(Trip trip, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
