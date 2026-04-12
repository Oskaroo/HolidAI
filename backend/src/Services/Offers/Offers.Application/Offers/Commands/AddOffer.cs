using System;
using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Dto;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Domain.Common.ValueObjects;
using HolidAI.Services.Offers.Domain.Entities;
using MediatR;

namespace HolidAI.Services.Offers.Application.Offers.Commands;

public class AddOffer
{
    public record Command(
        AddressDto Destination,
        DateTimeOffset DepartureDate,
        int DurationDays,
        string HotelName,
        int HotelStars,
        bool PassportRequired,
        decimal Price,
        string Currency,
        string Url) : IRequest<Response>;

    public record Response(long Id);

    public class Handler(IApplicationDbContext db, IOffersListCacheInvalidator listCache) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var destination = new Address(
                request.Destination.Country,
                request.Destination.City,
                request.Destination.Street,
                request.Destination.PostalCode);

            var offer = new Offer(
                destination,
                request.DepartureDate,
                request.DurationDays,
                request.HotelName,
                request.HotelStars,
                request.PassportRequired,
                request.Price,
                request.Currency,
                request.Url);

            db.Offers.Add(offer);
            await db.SaveChangesAsync(cancellationToken);
            await listCache.InvalidateAsync(cancellationToken);
            return new Response(offer.Id);
        }
    }
}
