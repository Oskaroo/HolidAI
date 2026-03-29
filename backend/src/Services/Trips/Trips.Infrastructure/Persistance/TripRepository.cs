using HolidAI.Services.Trips.Application.Ports;
using HolidAI.Services.Trips.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Trips.Infrastructure.Persistance;

public class TripRepository(ApplicationDbContext context) : ITripRepository
{
    public async Task<IReadOnlyList<Trip>> GetAsync(TripFilter filter, CancellationToken cancellationToken)
    {
        var query = context.Trips.AsQueryable();

        if (filter.Id.HasValue)
            query = query.Where(t => t.Id == filter.Id.Value);

        if (filter.DepartureFrom.HasValue)
            query = query.Where(t => t.DepartureDate >= filter.DepartureFrom.Value);

        if (filter.DepartureTo.HasValue)
            query = query.Where(t => t.DepartureDate <= filter.DepartureTo.Value);

        if (filter.PassportRequired.HasValue)
            query = query.Where(t => t.PassportRequired == filter.PassportRequired.Value);

        return await query
            .Skip(filter.Skip)
            .Take(filter.Take)
            .ToListAsync(cancellationToken);
    }

    public async Task<Trip?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        return await context.Trips.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Trip> AddAsync(Trip trip, CancellationToken cancellationToken)
    {
        context.Trips.Add(trip);
        await context.SaveChangesAsync(cancellationToken);
        return trip;
    }

    public async Task UpdateAsync(Trip trip, CancellationToken cancellationToken)
    {
        context.Trips.Update(trip);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var trip = await context.Trips
            .FirstAsync(t => t.Id == id, cancellationToken);

        context.Trips.Remove(trip);
        await context.SaveChangesAsync(cancellationToken);
    }
}
