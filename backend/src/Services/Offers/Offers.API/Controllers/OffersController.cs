using System.Security.Claims;
using HolidAI.Services.Offers.Application.Offers.Commands;
using HolidAI.Services.Offers.Application.Offers.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Offers.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OffersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<AddOffer.Response> Add([FromBody] AddOffer.Command request, CancellationToken cancellationToken)
        => await mediator.Send(request, cancellationToken);

    [HttpGet]
    [AllowAnonymous]
    public async Task<GetOffers.Response> Get([FromQuery] GetOffers.Query query, CancellationToken cancellationToken)
    {
        var exclude = User.Identity?.IsAuthenticated == true ? GetCurrentUserIdFromClaims() : (long?)null;
        return await mediator.Send(query with { ExcludeFavoritesForUserId = exclude }, cancellationToken);
    }

    [HttpGet("{id:long}")]
    [AllowAnonymous]
    public async Task<ActionResult<GetOffer.Response>> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOffer.Query(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("favorites")]
    // [Authorize]
    [AllowAnonymous]
    public async Task<GetFavorites.Response> GetFavorites(CancellationToken cancellationToken)
    {
        var userId = ResolveUserId();
        return await mediator.Send(new GetFavorites.Query(userId), cancellationToken);
    }

    [HttpPost("favorites/{offerId:long}")]
    // [Authorize]
    [AllowAnonymous]
    public async Task<AddToFavorites.Response> AddToFavorites(long offerId, CancellationToken cancellationToken)
    {
        var userId = ResolveUserId();
        return await mediator.Send(new AddToFavorites.Command(userId, offerId), cancellationToken);
    }

    [HttpDelete("favorites/{offerId:long}")]
    // [Authorize]
    [AllowAnonymous]
    public async Task<RemoveFromFavorites.Response> RemoveFromFavorites(long offerId, CancellationToken cancellationToken)
    {
        var userId = ResolveUserId();
        return await mediator.Send(new RemoveFromFavorites.Command(userId, offerId), cancellationToken);
    }

    private long ResolveUserId()
    {
        if (User.Identity?.IsAuthenticated == true)
            return GetCurrentUserIdFromClaims();
        return 1L;
    }

    private long GetCurrentUserIdFromClaims()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in claims.");
        return long.Parse(userIdClaim);
    }
}
