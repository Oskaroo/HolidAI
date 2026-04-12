namespace HolidAI.Services.Notifications.Application.Dto;

public record UserContactPreferencesDto(
    bool EmailContactAllowed,
    bool MarketingEmailsAllowed,
    bool ProductUpdatesAllowed,
    string? PreferredLocale);
