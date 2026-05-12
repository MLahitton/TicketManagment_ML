using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.ToTable("flights");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.FlightCode)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.AirlineId)
            .IsRequired();

        builder.Property(x => x.RouteId)
            .IsRequired();

        builder.Property(x => x.AircraftId)
            .IsRequired();

        builder.Property(x => x.DepartureDate)
            .IsRequired();

        builder.Property(x => x.EstimatedArrivalDate)
            .IsRequired();

        builder.Property(x => x.TotalCapacity)
            .IsRequired();

        builder.Property(x => x.AvailableSeats)
            .IsRequired();

        builder.Property(x => x.FlightStatusId)
            .IsRequired();

        builder.HasIndex(x => x.FlightCode).IsUnique();

        builder.HasOne<Airline>()
            .WithMany()
            .HasForeignKey(x => x.AirlineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Route>()
            .WithMany()
            .HasForeignKey(x => x.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Aircraft>()
            .WithMany()
            .HasForeignKey(x => x.AircraftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FlightStatus>()
            .WithMany()
            .HasForeignKey(x => x.FlightStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
