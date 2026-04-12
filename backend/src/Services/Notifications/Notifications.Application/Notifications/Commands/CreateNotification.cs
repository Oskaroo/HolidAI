using System;
using HolidAI.Services.Notifications.Application.Interfaces;
using HolidAI.Services.Notifications.Application.Messaging;
using HolidAI.Services.Notifications.Domain.Common;
using HolidAI.Services.Notifications.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NotificationEntity = HolidAI.Services.Notifications.Domain.Entities.Notification;

namespace HolidAI.Services.Notifications.Application.Notifications.Commands;

public class CreateNotification
{
    public record Command(
        long UserId,
        NotificationType Type,
        NotificationChannel Channel,
        string Subject,
        string Body,
        long? RelatedOfferId = null) : IRequest<Response>;

    public record Response(long Id, NotificationStatus Status);

    public class Handler(IApplicationDbContext db, INotificationDispatchPublisher publisher)
        : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            if (request.Channel == NotificationChannel.Email)
            {
                var prefs = await db.UserContactPreferences
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

                if (prefs is null || !prefs.EmailContactAllowed)
                    throw new InvalidOperationException("Użytkownik nie wyraził zgody na kontakt mailowy.");

                if (request.Type == NotificationType.Marketing && !prefs.MarketingEmailsAllowed)
                    throw new InvalidOperationException("Brak zgody na wiadomości marketingowe.");

                if (request.Type is NotificationType.ProductUpdate or NotificationType.Digest
                    && !prefs.ProductUpdatesAllowed)
                    throw new InvalidOperationException("Brak zgody na aktualizacje produktowe / digest.");
            }

            var entity = new NotificationEntity
            {
                UserId = request.UserId,
                Type = request.Type,
                Channel = request.Channel,
                Subject = request.Subject,
                Body = request.Body,
                Status = NotificationStatus.Pending,
                RelatedOfferId = request.RelatedOfferId,
            };

            db.Notifications.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var envelope = new NotificationDispatchEnvelope(
                entity.Id,
                entity.UserId,
                entity.Type.ToString(),
                entity.Channel.ToString(),
                entity.Subject,
                entity.Body,
                entity.RelatedOfferId);

            try
            {
                await publisher.PublishAsync(envelope, cancellationToken);
                entity.Status = NotificationStatus.Queued;
            }
            catch (Exception ex)
            {
                entity.Status = NotificationStatus.Failed;
                entity.LastError = ex.Message.Length > 2000 ? ex.Message[..2000] : ex.Message;
            }

            await db.SaveChangesAsync(cancellationToken);
            return new Response(entity.Id, entity.Status);
        }
    }
}
