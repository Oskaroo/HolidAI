using System;
using HolidAI.Services.Notifications.Domain.Common;

namespace HolidAI.Services.Notifications.Domain.Entities;

public class Notification : BaseEntity
{
    public long UserId { get; set; }
    public NotificationType Type { get; set; }
    public NotificationChannel Channel { get; set; }
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public NotificationStatus Status { get; set; }
    public string? LastError { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public long? RelatedOfferId { get; set; }
}
