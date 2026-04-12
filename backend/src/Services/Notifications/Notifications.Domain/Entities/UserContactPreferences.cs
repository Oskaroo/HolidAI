using System;

namespace HolidAI.Services.Notifications.Domain.Entities;

public class UserContactPreferences
{
    public long UserId { get; set; }
    public bool EmailContactAllowed { get; set; }
    public bool MarketingEmailsAllowed { get; set; }
    public bool ProductUpdatesAllowed { get; set; }
    public string? PreferredLocale { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
