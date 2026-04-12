using System.Security.Claims;
using HolidAI.Services.Notifications.Application.Notifications.Commands;
using HolidAI.Services.Notifications.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Notifications.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController(IMediator mediator) : ControllerBase
{
    public record CreateNotificationRequest(
        NotificationType Type,
        NotificationChannel Channel,
        string Subject,
        string Body,
        long? RelatedOfferId);

    [HttpPost]
    public async Task<CreateNotification.Response> Create(
        [FromBody] CreateNotificationRequest body,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        return await mediator.Send(
            new CreateNotification.Command(
                userId,
                body.Type,
                body.Channel,
                body.Subject,
                body.Body,
                body.RelatedOfferId),
            cancellationToken);
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in claims.");
        return long.Parse(userIdClaim);
    }
}
