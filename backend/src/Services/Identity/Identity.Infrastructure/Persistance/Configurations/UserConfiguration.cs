using HolidAI.Services.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidAI.Services.Identity.Infrastructure.Persistance.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.OwnsOne(u => u.Address, a =>
        {
            a.Property(x => x.Country).HasColumnName("Address_Country");
            a.Property(x => x.City).HasColumnName("Address_City");
            a.Property(x => x.Street).HasColumnName("Address_Street");
            a.Property(x => x.PostalCode).HasColumnName("Address_PostalCode");
        });
    }
}
