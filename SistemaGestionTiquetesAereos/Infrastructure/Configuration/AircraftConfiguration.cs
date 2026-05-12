using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
{
    public void Configure(EntityTypeBuilder<Aircraft> builder)
    {
        builder.ToTable("aircraft");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.TailNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.AircraftModelId)
            .IsRequired();

        builder.Property(x => x.AirlineId)
            .IsRequired();

        builder.Property(x => x.Capacity)
            .IsRequired();

        builder.HasIndex(x => x.TailNumber).IsUnique();

        builder.HasOne<AircraftModel>()
            .WithMany()
            .HasForeignKey(x => x.AircraftModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Airline>()
            .WithMany()
            .HasForeignKey(x => x.AirlineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
