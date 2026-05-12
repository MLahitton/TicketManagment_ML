using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class ReservationStatusTransitionConfiguration : IEntityTypeConfiguration<ReservationStatusTransition>
{
    public void Configure(EntityTypeBuilder<ReservationStatusTransition> builder)
    {
        builder.ToTable("reservation_status_transitions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.ReservationId)
            .IsRequired();

        builder.Property(x => x.FromStatusId)
            .IsRequired();

        builder.Property(x => x.ToStatusId)
            .IsRequired();

        builder.Property(x => x.ChangedAt)
            .IsRequired();



        builder.HasOne<Reservation>()
            .WithMany()
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ReservationStatus>()
            .WithMany()
            .HasForeignKey(x => x.FromStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ReservationStatus>()
            .WithMany()
            .HasForeignKey(x => x.ToStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
