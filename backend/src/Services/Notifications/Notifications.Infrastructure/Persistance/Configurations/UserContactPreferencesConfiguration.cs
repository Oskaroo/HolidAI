using HolidAI.Services.Notifications.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidAI.Services.Notifications.Infrastructure.Persistance.Configurations;

public class UserContactPreferencesConfiguration : IEntityTypeConfiguration<UserContactPreferences>
{
    public void Configure(EntityTypeBuilder<UserContactPreferences> builder)
    {
        builder.ToTable("UserContactPreferences");
        builder.HasKey(x => x.UserId);
        builder.Property(x => x.PreferredLocale).HasMaxLength(16);
    }
}
