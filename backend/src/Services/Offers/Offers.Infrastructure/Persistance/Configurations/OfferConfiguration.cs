using HolidAI.Services.Offers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");

        builder.OwnsOne(o => o.Destination, d =>
        {
            d.Property(x => x.Country).HasColumnName("Destination_Country");
            d.Property(x => x.City).HasColumnName("Destination_City");
            d.Property(x => x.Street).HasColumnName("Destination_Street");
            d.Property(x => x.PostalCode).HasColumnName("Destination_PostalCode");
        });
    }
}
