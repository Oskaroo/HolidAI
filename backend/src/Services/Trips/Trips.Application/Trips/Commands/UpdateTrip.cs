using HolidAI.Services.Trips.Application.Dto;
using HolidAI.Services.Trips.Application.Ports;
using HolidAI.Services.Trips.Domain.Common.ValueObjects;
using HolidAI.Services.Trips.Domain.Entities;
using MediatR;

namespace HolidAI.Services.Trips.Application.Trips.Commands;

public class UpdateTrip
{
    public record Command(
        long Id,
        AddressDto Destination,
        DateTimeOffset DepartureDate,
        int DurationDays,
        string HotelName,
        int HotelStars,
        bool PassportRequired) : IRequest<Response>;

    public record Response(long Id);

    public class Handler(ITripRepository tripRepository) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var destination = new Address(
                request.Destination.Country,
                request.Destination.City,
                request.Destination.Street,
                request.Destination.PostalCode);

            var trip = new Trip(
                destination,
                request.DepartureDate,
                request.DurationDays,
                request.HotelName,
                request.HotelStars,
                request.PassportRequired);

            trip.Id = request.Id;
            await tripRepository.UpdateAsync(trip, cancellationToken);

            return new Response(request.Id);
        }
    }
}
