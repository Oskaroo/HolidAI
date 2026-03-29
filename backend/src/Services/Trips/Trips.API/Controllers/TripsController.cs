using HolidAI.Services.Trips.Application.Trips.Commands;
using HolidAI.Services.Trips.Application.Trips.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Trips.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<GetTrips.Response> Get([FromQuery] GetTrips.Query query, CancellationToken cancellationToken)
        => await mediator.Send(query, cancellationToken);

    [HttpPost]
    public async Task<CreateTrip.Response> Create([FromBody] CreateTrip.Command request, CancellationToken cancellationToken)
        => await mediator.Send(request, cancellationToken);

    [HttpPut("{id:long}")]
    public async Task<UpdateTrip.Response> Update(long id, [FromBody] UpdateTrip.Command request, CancellationToken cancellationToken)
        => await mediator.Send(request with { Id = id }, cancellationToken);

    [HttpDelete("{id:long}")]
    public async Task<DeleteTrip.Response> Delete(long id, CancellationToken cancellationToken)
        => await mediator.Send(new DeleteTrip.Command(id), cancellationToken);
}
