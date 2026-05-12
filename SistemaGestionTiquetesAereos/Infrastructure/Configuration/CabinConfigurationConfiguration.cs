using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class CabinConfigurationConfiguration : IEntityTypeConfiguration<CabinConfiguration>
{
    public void Configure(EntityTypeBuilder<CabinConfiguration> builder)
    {
        builder.ToTable("cabin_configurations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.AircraftId)
            .IsRequired();

        builder.Property(x => x.CabinTypeId)
            .IsRequired();

        builder.Property(x => x.SeatCount)
            .IsRequired();



        builder.HasOne<Aircraft>()
            .WithMany()
            .HasForeignKey(x => x.AircraftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CabinType>()
            .WithMany()
            .HasForeignKey(x => x.CabinTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
