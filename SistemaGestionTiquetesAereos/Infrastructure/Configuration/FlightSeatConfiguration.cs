using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class FlightSeatConfiguration : IEntityTypeConfiguration<FlightSeat>
{
    public void Configure(EntityTypeBuilder<FlightSeat> builder)
    {
        builder.ToTable("flight_seats");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.FlightId)
            .IsRequired();

        builder.Property(x => x.SeatNumber)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.SeatLocationTypeId)
            .IsRequired();

        builder.Property(x => x.AvailabilityStatusId)
            .IsRequired();



        builder.HasOne<Flight>()
            .WithMany()
            .HasForeignKey(x => x.FlightId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SeatLocationType>()
            .WithMany()
            .HasForeignKey(x => x.SeatLocationTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AvailabilityStatus>()
            .WithMany()
            .HasForeignKey(x => x.AvailabilityStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
