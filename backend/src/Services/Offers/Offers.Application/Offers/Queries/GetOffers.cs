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

public class GetOffers
{
    public record Query(
        long? Id = null,
        DateTimeOffset? DepartureFrom = null,
        DateTimeOffset? DepartureTo = null,
        bool? PassportRequired = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null) : IRequest<Response>;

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
        string Currency);

    public class Handler(IApplicationDbContext db) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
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

            var offers = await query
                .OrderBy(o => o.DepartureDate)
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
            offer.Currency);
    }
}
