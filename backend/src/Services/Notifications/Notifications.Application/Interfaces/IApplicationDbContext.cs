using HolidAI.Services.Notifications.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Notifications.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<UserContactPreferences> UserContactPreferences { get; }
    DbSet<Notification> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
