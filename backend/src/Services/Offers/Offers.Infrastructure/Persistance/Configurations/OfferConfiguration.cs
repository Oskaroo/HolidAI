using HolidAI.Services.Offers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");

        // Get-only: bez jawnej rejestracji EF Core 10 może pominąć kolumny (PendingModelChangesWarning przy Migrate).
        builder.Property(o => o.DepartureDate);
        builder.Property(o => o.DurationDays);
        builder.Property(o => o.HotelName);
        builder.Property(o => o.HotelStars);
        builder.Property(o => o.PassportRequired);
        builder.Property(o => o.Price);
        builder.Property(o => o.Currency);

        builder.Property(o => o.Url)
            .HasMaxLength(2048)
            .IsRequired();

        builder.OwnsOne(o => o.Destination, d =>
        {
            d.Property(x => x.Country).HasColumnName("Destination_Country");
            d.Property(x => x.City).HasColumnName("Destination_City");
            d.Property(x => x.Street).HasColumnName("Destination_Street");
            d.Property(x => x.PostalCode).HasColumnName("Destination_PostalCode");
        });
    }
}
