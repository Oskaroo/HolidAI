using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Dto;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Application.Offers;
using HolidAI.Services.Offers.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Offers.Application.Offers.Queries;

public class GetOffers
{
    public record Query(long? Id = null, DateTimeOffset? DepartureFrom = null, DateTimeOffset? DepartureTo = null,
        bool? PassportRequired = null, decimal? MinPrice = null, decimal? MaxPrice = null,
        long? ExcludeFavoritesForUserId = null) : IRequest<Response>;

    public record Response(IReadOnlyList<Item> Offers);

    public record Item(long Id, AddressDto Destination, DateTimeOffset DepartureDate, int DurationDays,
        string HotelName, int HotelStars, bool PassportRequired, decimal Price,
        string Currency, string Url);

    public class Handler(IApplicationDbContext db, IRedisService redis) : IRequestHandler<Query, Response>
    {
        private static readonly TimeSpan ListTtl = TimeSpan.FromSeconds(60);

        private static readonly JsonSerializerOptions CacheJsonOptions = new(JsonSerializerDefaults.Web);

        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            var cacheKey = BuildListCacheKey(request);
            var cachedBytes = await redis.GetBytesAsync(cacheKey, cancellationToken);
            if (cachedBytes is not null)
            {
                try
                {
                    var cachedJson = DecompressUtf8(cachedBytes);
                    var parsed = JsonSerializer.Deserialize<Response>(cachedJson, CacheJsonOptions);
                    if (parsed is not null)
                        return parsed;
                }
                catch (JsonException)
                {
                }
                catch (InvalidDataException)
                {
                }
            }

            var query = db.Offers.AsQueryable();

            if (request.Id.HasValue)
                query = query.Where(o => o.Id == request.Id.Value);
            if (request.DepartureFrom.HasValue)
                query = query.Where(o => o.DepartureDate >= request.DepartureFrom.Value);
            if (request.DepartureTo.HasValue)
                query = query.Where(o => o.DepartureDate <= request.DepartureTo.Value);
            if (request.PassportRequired.HasValue)
                query = query.Where(o => o.PassportRequired == request.PassportRequired.Value);
            if (request.MinPrice.HasValue)
                query = query.Where(o => o.Price >= request.MinPrice.Value);
            if (request.MaxPrice.HasValue)
                query = query.Where(o => o.Price <= request.MaxPrice.Value);
            if (request.ExcludeFavoritesForUserId.HasValue)
            {
                var userId = request.ExcludeFavoritesForUserId.Value;
                query = query.Where(o =>
                    !db.UserFavorites.Any(f => f.UserId == userId && f.OfferId == o.Id));
            }

            var offers = await query
                .OrderBy(o => o.DepartureDate)
                .ToListAsync(cancellationToken);

            var response = new Response(offers.Select(Map).ToList());
            var payloadJson = JsonSerializer.Serialize(response, CacheJsonOptions);
            var compressed = CompressUtf8(payloadJson);
            await redis.SetBytesAsync(cacheKey, compressed, ListTtl, cancellationToken);

            return response;
        }

        private static string BuildListCacheKey(Query q)
        {
            static string O(DateTimeOffset? v) => v?.ToString("O", CultureInfo.InvariantCulture) ?? "";
            static string M(decimal? v) => v?.ToString(CultureInfo.InvariantCulture) ?? "";
            static string U(long? v) => v?.ToString(CultureInfo.InvariantCulture) ?? "anon";

            return $"{OffersListCacheKeys.ListKeyPrefix}{q.Id}|{O(q.DepartureFrom)}|{O(q.DepartureTo)}|{q.PassportRequired}|{M(q.MinPrice)}|{M(q.MaxPrice)}|u={U(q.ExcludeFavoritesForUserId)}";
        }

        private static byte[] CompressUtf8(string json)
        {
            var utf8 = Encoding.UTF8.GetBytes(json);
            using var output = new MemoryStream();
            using (var gz = new GZipStream(output, CompressionLevel.SmallestSize, leaveOpen: true))
                gz.Write(utf8, 0, utf8.Length);
            return output.ToArray();
        }

        private static string DecompressUtf8(byte[] compressed)
        {
            using var input = new MemoryStream(compressed, writable: false);
            using var gz = new GZipStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream(capacity: compressed.Length * 4);
            gz.CopyTo(output);
            return Encoding.UTF8.GetString(output.ToArray());
        }

        private static Item Map(Offer offer) => new(
            offer.Id,
            new AddressDto(
                offer.Destination.Country,
                offer.Destination.City,
                offer.Destination.Street,
                offer.Destination.PostalCode),
            offer.DepartureDate,
            offer.DurationDays,
            offer.HotelName,
            offer.HotelStars,
            offer.PassportRequired,
            offer.Price,
            offer.Currency,
            offer.Url);
    }
}
