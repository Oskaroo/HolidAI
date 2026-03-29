using System;

namespace HolidAI.Services.Offers.Domain.Entities;

public class UserFavorite
{
    public long UserId { get; set; }
    public long OfferId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Offer Offer { get; set; } = null!;
}
