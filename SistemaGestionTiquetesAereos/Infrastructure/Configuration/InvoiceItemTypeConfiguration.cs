using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class InvoiceItemTypeConfiguration : IEntityTypeConfiguration<InvoiceItemType>
{
    public void Configure(EntityTypeBuilder<InvoiceItemType> builder)
    {
        builder.ToTable("invoice_item_types");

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
            .HasMaxLength(80)
            .IsRequired();

        builder.HasIndex(x => x.Name).IsUnique();


    }
}
