using HolidAI.Services.Identity.Application.Ports;
using HolidAI.Services.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Identity.Infrastructure.Persistance;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<IReadOnlyList<User>> GetAsync(UserFilter filter, CancellationToken cancellationToken)
    {
        var query = context.Users.AsQueryable();

        if (filter.Id.HasValue)
            query = query.Where(u => u.Id == filter.Id.Value);

        if (filter.Email is not null)
            query = query.Where(u => u.Email == filter.Email);

        return await query
            .Skip(filter.Skip)
            .Take(filter.Take)
            .ToListAsync(cancellationToken);
    }

    public async Task<User?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        return await context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstAsync(u => u.Id == id, cancellationToken);

        context.Users.Remove(user);
        await context.SaveChangesAsync(cancellationToken);
    }
}
