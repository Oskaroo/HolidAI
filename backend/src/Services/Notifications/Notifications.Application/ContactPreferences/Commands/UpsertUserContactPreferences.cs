using HolidAI.Services.Notifications.Application.Dto;
using HolidAI.Services.Notifications.Application.Interfaces;
using HolidAI.Services.Notifications.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Notifications.Application.ContactPreferences.Commands;

public class UpsertUserContactPreferences
{
    public record Command(long UserId, UserContactPreferencesDto Preferences) : IRequest<UserContactPreferencesDto>;

    public class Handler(IApplicationDbContext db) : IRequestHandler<Command, UserContactPreferencesDto>
    {
        public async Task<UserContactPreferencesDto> Handle(Command request, CancellationToken cancellationToken)
        {
            var row = await db.UserContactPreferences
                .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

            if (row is null)
            {
                row = new UserContactPreferences { UserId = request.UserId };
                db.UserContactPreferences.Add(row);
            }

            row.EmailContactAllowed = request.Preferences.EmailContactAllowed;
            row.MarketingEmailsAllowed = request.Preferences.MarketingEmailsAllowed;
            row.ProductUpdatesAllowed = request.Preferences.ProductUpdatesAllowed;
            row.PreferredLocale = request.Preferences.PreferredLocale;
            row.UpdatedAt = DateTimeOffset.UtcNow;

            await db.SaveChangesAsync(cancellationToken);

            return new UserContactPreferencesDto(
                row.EmailContactAllowed,
                row.MarketingEmailsAllowed,
                row.ProductUpdatesAllowed,
                row.PreferredLocale);
        }
    }
}
