using System;
using System.Security.Authentication;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Infrastructure.Persistance;
using HolidAI.Services.Offers.Infrastructure.Services.Redis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace HolidAI.Services.Offers.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(o => o.UseNpgsql(connectionString));
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = CreateRedisConfigurationOptions(configuration);
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddSingleton<IRedisService, RedisService>();
        services.AddSingleton<IOffersListCacheInvalidator, RedisOffersListCacheInvalidator>();
        return services;
    }
    
    private static ConfigurationOptions CreateRedisConfigurationOptions(IConfiguration configuration)
    {
        var host = configuration["Redis:Host"];
        ConfigurationOptions options;
        if (!string.IsNullOrWhiteSpace(host))
        {
            var port = configuration.GetValue("Redis:Port", 6379);
            options = new ConfigurationOptions { AbortOnConnectFail = false };
            options.EndPoints.Add(host, port);
            var user = configuration["Redis:User"];
            if (!string.IsNullOrWhiteSpace(user))
                options.User = user;
            var password = configuration["Redis:Password"];
            if (!string.IsNullOrEmpty(password))
                options.Password = password;
            options.Ssl = configuration.GetValue("Redis:Ssl", false);
        }
        else
        {
            var redisConnectionString = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException(
                    "Redis invalid connection hosting: (Host, Port, User, Password, Ssl) albo ConnectionStrings:Redis.");
            options = ConfigurationOptions.Parse(redisConnectionString);
            options.AbortOnConnectFail = false;
        }

        if (options.Ssl)
        {
            options.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13;
            options.CheckCertificateRevocation = false;
        }

        var syncMs = configuration.GetValue<int?>("Redis:SyncTimeoutMs");
        if (syncMs is > 0)
            options.SyncTimeout = syncMs.Value;
        var asyncMs = configuration.GetValue<int?>("Redis:AsyncTimeoutMs");
        if (asyncMs is > 0)
            options.AsyncTimeout = asyncMs.Value;

        return options;
    }
}
