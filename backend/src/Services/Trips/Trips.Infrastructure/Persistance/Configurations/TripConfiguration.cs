using HolidAI.Services.Trips.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidAI.Services.Trips.Infrastructure.Persistance.Configurations;

public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("Trips");

        builder.OwnsOne(t => t.Destination, d =>
        {
            d.Property(x => x.Country).HasColumnName("Destination_Country");
            d.Property(x => x.City).HasColumnName("Destination_City");
            d.Property(x => x.Street).HasColumnName("Destination_Street");
            d.Property(x => x.PostalCode).HasColumnName("Destination_PostalCode");
        });
    }
}
