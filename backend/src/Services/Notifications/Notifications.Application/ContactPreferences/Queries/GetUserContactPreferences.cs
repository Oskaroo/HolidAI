using HolidAI.Services.Notifications.Application.Dto;
using HolidAI.Services.Notifications.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Notifications.Application.ContactPreferences.Queries;

public class GetUserContactPreferences
{
    public record Query(long UserId) : IRequest<UserContactPreferencesDto>;

    public class Handler(IApplicationDbContext db) : IRequestHandler<Query, UserContactPreferencesDto>
    {
        public async Task<UserContactPreferencesDto> Handle(Query request, CancellationToken cancellationToken)
        {
            var row = await db.UserContactPreferences
                .FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);

            if (row is null)
            {
                return new UserContactPreferencesDto(
                    EmailContactAllowed: false,
                    MarketingEmailsAllowed: false,
                    ProductUpdatesAllowed: false,
                    PreferredLocale: null);
            }

            return new UserContactPreferencesDto(
                row.EmailContactAllowed,
                row.MarketingEmailsAllowed,
                row.ProductUpdatesAllowed,
                row.PreferredLocale);
        }
    }
}
