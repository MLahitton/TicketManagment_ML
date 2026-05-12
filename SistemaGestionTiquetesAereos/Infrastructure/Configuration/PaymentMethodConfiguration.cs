using AirlineTicketSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineTicketSystem.Infrastructure.Configuration;

public sealed class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.ToTable("payment_methods");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.ClientId)
            .IsRequired();

        builder.Property(x => x.PaymentMethodTypeId)
            .IsRequired();

        builder.Property(x => x.CardIssuerId)
            .IsRequired(false);

        builder.Property(x => x.CardTypeId)
            .IsRequired(false);

        builder.Property(x => x.LastFour)
            .HasMaxLength(4)
            .IsRequired();



        builder.HasOne<Client>()
            .WithMany()
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PaymentMethodType>()
            .WithMany()
            .HasForeignKey(x => x.PaymentMethodTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CardIssuer>()
            .WithMany()
            .HasForeignKey(x => x.CardIssuerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<CardType>()
            .WithMany()
            .HasForeignKey(x => x.CardTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
