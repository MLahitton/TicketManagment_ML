using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class StaffAvailabilityConfiguration : IEntityTypeConfiguration<StaffAvailability>
{
    public void Configure(EntityTypeBuilder<StaffAvailability> builder)
    {
        builder.ToTable("staff_availabilities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.StaffId)
            .IsRequired();

        builder.Property(x => x.AvailabilityStatusId)
            .IsRequired();

        builder.Property(x => x.AvailableFrom)
            .IsRequired();

        builder.Property(x => x.AvailableTo)
            .IsRequired(false);



        builder.HasOne<Staff>()
            .WithMany()
            .HasForeignKey(x => x.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AvailabilityStatus>()
            .WithMany()
            .HasForeignKey(x => x.AvailabilityStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
