using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Domain.Common.ValueObjects;
using HolidAI.Services.Offers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Seeding;

public static class OffersDataSeeder
{
    private static readonly (string Country, string City)[] Destinations =
    [
        ("Grecja", "Rodos"), ("Grecja", "Kreta"), ("Hiszpania", "Majorka"), ("Hiszpania", "Teneryfa"),
        ("Włochy", "Sardynia"), ("Włochy", "Sycylia"), ("Chorwacja", "Split"), ("Chorwacja", "Dubrownik"),
        ("Portugalia", "Algarve"), ("Turcja", "Antalya"), ("Egipt", "Hurghada"), ("Tunezja", "Hammamet"),
        ("Cypr", "Limassol"), ("Malta", "Valletta"), ("Francja", "Nicea"), ("Bułgaria", "Złote Piaski"),
    ];

    public static async Task SeedIfEmptyAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        if (!configuration.GetValue("DataSeeding:SeedOffersIfEmpty", false))
            return;

        var targetCount = configuration.GetValue("DataSeeding:OfferCount", 2500);
        if (targetCount < 1)
            return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var existing = await db.Offers.CountAsync(cancellationToken);
        if (existing > 0)
            return;

        var baseDeparture = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero);
        const int batchSize = 250;

        for (var offset = 0; offset < targetCount; offset += batchSize)
        {
            var take = Math.Min(batchSize, targetCount - offset);
            var batch = new List<Offer>(take);

            for (var i = 0; i < take; i++)
            {
                var n = offset + i;
                var dest = Destinations[n % Destinations.Length];
                var offer = new Offer(
                    new Address(dest.Country, dest.City, $"Seeded ul. {n % 200}", $"{10000 + (n % 8999):D5}"),
                    baseDeparture.AddDays(n % 400),
                    3 + (n % 12),
                    $"Hotel Demo {(n % 80) + 1} {dest.City}",
                    1 + (n % 5),
                    n % 4 == 0,
                    800m + (n % 250) * 40m,
                    "PLN",
                    $"https://example.com/offers/seed-{n}");

                batch.Add(offer);
            }

            db.Offers.AddRange(batch);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
