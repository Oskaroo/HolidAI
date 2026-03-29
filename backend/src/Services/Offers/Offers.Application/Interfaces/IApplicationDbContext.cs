using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Offers.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Offer> Offers { get; }
    DbSet<UserFavorite> UserFavorites { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
