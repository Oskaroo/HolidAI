using HolidAI.Services.Identity.Domain.Common;
using HolidAI.Services.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Identity.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; set; }
    
    List<BaseEntity> CreatedEntities { get; }
    List<BaseEntity> UpdatedEntities { get; }
    List<BaseEntity> DeletedEntities { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}