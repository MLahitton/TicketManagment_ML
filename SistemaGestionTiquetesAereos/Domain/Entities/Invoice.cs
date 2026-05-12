using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Invoice : BaseEntity
{
    public Guid ReservationId { get; private set; }
    public string InvoiceNumber { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; }
    public DateTime IssuedAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Invoice()
    {
    }

    public Invoice(Guid reservationId, string invoiceNumber, decimal totalAmount, string currency, DateTime issuedAt)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(invoiceNumber))
        {
            throw new InvalidDomainStateException("InvoiceNumber is required.");
        }
        if ((invoiceNumber ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("InvoiceNumber length cannot exceed 30.");
        }

        if (totalAmount < 0)
        {
            throw new InvalidDomainStateException("TotalAmount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidDomainStateException("Currency is required.");
        }
        if ((currency ?? string.Empty).Trim().Length > 3)
        {
            throw new InvalidDomainStateException("Currency length cannot exceed 3.");
        }

        if (issuedAt == default)
        {
            throw new InvalidDomainStateException("IssuedAt is required.");
        }
        ReservationId = reservationId;
        InvoiceNumber = NormalizeInvoiceNumber(invoiceNumber);
        TotalAmount = totalAmount;
        Currency = NormalizeCurrency(currency);
        IssuedAt = issuedAt;
    }

    public void Update(Guid reservationId, string invoiceNumber, decimal totalAmount, string currency, DateTime issuedAt)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(invoiceNumber))
        {
            throw new InvalidDomainStateException("InvoiceNumber is required.");
        }
        if ((invoiceNumber ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("InvoiceNumber length cannot exceed 30.");
        }

        if (totalAmount < 0)
        {
            throw new InvalidDomainStateException("TotalAmount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidDomainStateException("Currency is required.");
        }
        if ((currency ?? string.Empty).Trim().Length > 3)
        {
            throw new InvalidDomainStateException("Currency length cannot exceed 3.");
        }

        if (issuedAt == default)
        {
            throw new InvalidDomainStateException("IssuedAt is required.");
        }
        ReservationId = reservationId;
        InvoiceNumber = NormalizeInvoiceNumber(invoiceNumber);
        TotalAmount = totalAmount;
        Currency = NormalizeCurrency(currency);
        IssuedAt = issuedAt;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    private static string NormalizeInvoiceNumber(string value)
    {
        return value.Trim();
    }

    private static string NormalizeCurrency(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
