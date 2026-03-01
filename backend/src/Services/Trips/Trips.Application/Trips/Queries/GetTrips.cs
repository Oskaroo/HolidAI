using HolidAI.Services.Trips.Application.Dto;
using HolidAI.Services.Trips.Application.Ports;
using HolidAI.Services.Trips.Domain.Entities;
using MediatR;

namespace HolidAI.Services.Trips.Application.Trips.Queries;

public class GetTrips
{
    public record Query(
        long? Id = null,
        DateTimeOffset? DepartureFrom = null,
        DateTimeOffset? DepartureTo = null,
        bool? PassportRequired = null,
        int Skip = 0,
        int Take = 50) : IRequest<Response>;

    public record Response(IReadOnlyList<Item> Trips);

    public record Item(
        long Id,
        AddressDto Destination,
        DateTimeOffset DepartureDate,
        int DurationDays,
        string HotelName,
        int HotelStars,
        bool PassportRequired);

    public class Handler(ITripRepository tripRepository) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            var filter = new TripFilter(request.Id, request.DepartureFrom, request.DepartureTo,
                request.PassportRequired, request.Skip, request.Take);

            var trips = await tripRepository.GetAsync(filter, cancellationToken);
            return new Response(trips.Select(Map).ToList());
        }

        private static Item Map(Trip trip) => new(
            trip.Id,
            new AddressDto(trip.Destination.Country, trip.Destination.City, trip.Destination.Street, trip.Destination.PostalCode),
            trip.DepartureDate,
            trip.DurationDays,
            trip.HotelName,
            trip.HotelStars,
            trip.PassportRequired);
    }
}
