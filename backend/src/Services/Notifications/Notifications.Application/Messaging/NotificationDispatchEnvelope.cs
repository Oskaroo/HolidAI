namespace HolidAI.Services.Notifications.Application.Messaging;

public record NotificationDispatchEnvelope(
    long NotificationId,
    long UserId,
    string Type,
    string Channel,
    string Subject,
    string Body,
    long? RelatedOfferId);
