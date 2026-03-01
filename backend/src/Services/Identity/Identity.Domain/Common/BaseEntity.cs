namespace HolidAI.Services.Identity.Domain.Common;

public class BaseEntity
{
    public long Id { get; set; }
    
    public bool IsDeleted { get; set; } = false;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}