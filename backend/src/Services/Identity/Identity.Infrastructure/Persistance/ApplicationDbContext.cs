using System.Linq.Expressions;
using System.Reflection;
using HolidAI.Services.Identity.Application.Interfaces;
using HolidAI.Services.Identity.Domain.Common;
using HolidAI.Services.Identity.Domain.Common.Enums;
using HolidAI.Services.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace HolidAI.Services.Identity.Infrastructure.Persistance;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users { get; set; }
    
    public List<BaseEntity> CreatedEntities { get; } = new();
    public List<BaseEntity> UpdatedEntities { get; } = new();
    public List<BaseEntity> DeletedEntities { get; } = new();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
                    break;
                case EntityState.Deleted:
                    entry.Entity.DeletedAt = DateTimeOffset.UtcNow;
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    break;
            }
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Expression<Func<BaseEntity, bool>> filter = e => !e.IsDeleted;

        foreach (var et in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(et.ClrType))
                continue;
            
            et.FindProperty(nameof(BaseEntity.CreatedAt))?.SetDefaultValueSql("CURRENT_TIMESTAMP");
            var parameter = Expression.Parameter(et.ClrType);
            var body = ReplacingExpressionVisitor
                .Replace(filter.Parameters.First(), parameter, filter.Body);
            var lambda = Expression.Lambda(body, parameter);
            et.SetQueryFilter(lambda);
        }

        modelBuilder.HasPostgresEnum<UserRole>();

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        base.OnModelCreating(modelBuilder);
    }
}