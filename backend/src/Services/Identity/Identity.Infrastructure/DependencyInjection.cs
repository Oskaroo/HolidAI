using HolidAI.Services.Identity.Application.Interfaces;
using HolidAI.Services.Identity.Infrastructure.Identity;
using HolidAI.Services.Identity.Infrastructure.Persistance;
using HolidAI.Services.Identity.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HolidAI.Services.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(connectionString));
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }
}
