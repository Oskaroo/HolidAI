using HolidAI.Services.Identity.Application.Users.Commands;
using HolidAI.Services.Identity.Application.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Identity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<GetUsers.Response> Get([FromQuery] GetUsers.Query query, CancellationToken cancellationToken)
        => await mediator.Send(query, cancellationToken);

    [HttpPost]
    public async Task<CreateUser.Response> Create([FromBody] CreateUser.Command request, CancellationToken cancellationToken)
        => await mediator.Send(request, cancellationToken);

    [HttpPut("{id:long}")]
    public async Task<UpdateUser.Response> Update(long id, [FromBody] UpdateUser.Command request, CancellationToken cancellationToken)
        => await mediator.Send(request with { Id = id }, cancellationToken);

    [HttpDelete("{id:long}")]
    public async Task<DeleteUser.Response> Delete(long id, CancellationToken cancellationToken)
        => await mediator.Send(new DeleteUser.Command(id), cancellationToken);
}
