using System;
using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Dto;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Offers.Application.Offers.Queries;

public class GetOffer
{
    public record Query(long Id) : IRequest<Response?>;

    public record Response(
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

    public class Handler(IApplicationDbContext db) : IRequestHandler<Query, Response?>
    {
        public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
        {
            var offer = await db.Offers.FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
            return offer is null ? null : Map(offer);
        }

        private static Response Map(Offer offer) => new(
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
