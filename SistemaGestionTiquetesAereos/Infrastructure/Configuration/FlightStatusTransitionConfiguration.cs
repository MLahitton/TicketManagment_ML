using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class FlightStatusTransitionConfiguration : IEntityTypeConfiguration<FlightStatusTransition>
{
    public void Configure(EntityTypeBuilder<FlightStatusTransition> builder)
    {
        builder.ToTable("flight_status_transitions");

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

        builder.Property(x => x.FromStatusId)
            .IsRequired();

        builder.Property(x => x.ToStatusId)
            .IsRequired();

        builder.Property(x => x.ChangedAt)
            .IsRequired();



        builder.HasOne<Flight>()
            .WithMany()
            .HasForeignKey(x => x.FlightId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FlightStatus>()
            .WithMany()
            .HasForeignKey(x => x.FromStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FlightStatus>()
            .WithMany()
            .HasForeignKey(x => x.ToStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
