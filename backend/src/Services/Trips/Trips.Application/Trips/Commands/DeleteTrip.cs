using HolidAI.Services.Trips.Application.Ports;
using MediatR;

namespace HolidAI.Services.Trips.Application.Trips.Commands;

public class DeleteTrip
{
    public record Command(long Id) : IRequest<Response>;
    public record Response(long Id);

    public class Handler(ITripRepository tripRepository) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            await tripRepository.DeleteAsync(request.Id, cancellationToken);

            return new Response(request.Id);
        }
    }
}
