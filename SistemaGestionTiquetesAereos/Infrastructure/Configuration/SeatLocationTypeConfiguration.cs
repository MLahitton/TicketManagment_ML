using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class SeatLocationTypeConfiguration : IEntityTypeConfiguration<SeatLocationType>
{
    public void Configure(EntityTypeBuilder<SeatLocationType> builder)
    {
        builder.ToTable("seat_location_types");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(60)
            .IsRequired();

        builder.HasIndex(x => x.Name).IsUnique();


    }
}
