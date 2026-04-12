using System.Security.Claims;
using HolidAI.Services.Notifications.Application.ContactPreferences.Commands;
using HolidAI.Services.Notifications.Application.ContactPreferences.Queries;
using HolidAI.Services.Notifications.Application.Dto;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Notifications.API.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController(IMediator mediator) : ControllerBase
{
    [HttpGet("contact-preferences")]
    public async Task<UserContactPreferencesDto> GetContactPreferences(CancellationToken cancellationToken)
        => await mediator.Send(new GetUserContactPreferences.Query(GetCurrentUserId()), cancellationToken);

    [HttpPut("contact-preferences")]
    public async Task<UserContactPreferencesDto> PutContactPreferences(
        [FromBody] UserContactPreferencesDto preferences,
        CancellationToken cancellationToken)
        => await mediator.Send(new UpsertUserContactPreferences.Command(GetCurrentUserId(), preferences), cancellationToken);

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in claims.");
        return long.Parse(userIdClaim);
    }
}
