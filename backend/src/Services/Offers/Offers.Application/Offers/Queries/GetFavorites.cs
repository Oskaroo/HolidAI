using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Dto;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Offers.Application.Offers.Queries;

public class GetFavorites
{
    public record Query(long UserId) : IRequest<Response>;

    public record Response(IReadOnlyList<Item> Offers);

    public record Item(
        long Id,
        AddressDto Destination,
        DateTimeOffset DepartureDate,
        int DurationDays,
        string HotelName,
        int HotelStars,
        bool PassportRequired,
        decimal Price,
        string Currency,
        string Url);

    public class Handler(IApplicationDbContext db) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            var offers = await db.UserFavorites
                .Where(uf => uf.UserId == request.UserId)
                .Include(uf => uf.Offer)
                .OrderByDescending(uf => uf.CreatedAt)
                .Select(uf => uf.Offer)
                .ToListAsync(cancellationToken);

            return new Response(offers.Select(Map).ToList());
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
