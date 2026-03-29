using HolidAI.Services.Offers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Configurations;

public class UserFavoriteConfiguration : IEntityTypeConfiguration<UserFavorite>
{
    public void Configure(EntityTypeBuilder<UserFavorite> builder)
    {
        builder.ToTable("UserFavorites");

        builder.HasKey(uf => new { uf.UserId, uf.OfferId });

        builder.Property(uf => uf.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(uf => uf.Offer)
            .WithMany()
            .HasForeignKey(uf => uf.OfferId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
