using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HolidAI.Services.Offers.Infrastructure.Persistance;

/// <summary>
/// Umożliwia <c>dotnet ef migrations</c> / <c>database update</c> bez uruchamiania hosta ASP.NET
/// (rozwiązuje: Unable to resolve DbContextOptions przy design-time).
/// </summary>
public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private const string FallbackConnectionString =
        "User ID=postgres;Password=postgres;Host=localhost;Port=5432;Database=HolidAI_OffersDb;Trust Server Certificate=True";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var apiProjectPath = ResolveOffersApiDirectory();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? FallbackConnectionString;

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(connectionString);
        return new ApplicationDbContext(optionsBuilder.Options);
    }

    private static string ResolveOffersApiDirectory()
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
        {
            if (dir.Name == "Offers.API" && File.Exists(Path.Combine(dir.FullName, "Offers.API.csproj")))
                return dir.FullName;

            var nested = Path.Combine(dir.FullName, "src", "Services", "Offers", "Offers.API");
            if (File.Exists(Path.Combine(nested, "Offers.API.csproj")))
                return nested;
        }

        return Directory.GetCurrentDirectory();
    }
}
