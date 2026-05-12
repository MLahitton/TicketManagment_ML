using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public Guid InvoiceId { get; private set; }
    public Guid PaymentMethodId { get; private set; }
    public Guid PaymentStatusId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime PaidAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Payment()
    {
    }

    public Payment(Guid invoiceId, Guid paymentMethodId, Guid paymentStatusId, decimal amount, DateTime paidAt)
    {
        if (invoiceId == Guid.Empty)
        {
            throw new InvalidDomainStateException("InvoiceId cannot be empty.");
        }

        if (paymentMethodId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PaymentMethodId cannot be empty.");
        }

        if (paymentStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PaymentStatusId cannot be empty.");
        }

        if (amount < 0)
        {
            throw new InvalidDomainStateException("Amount cannot be negative.");
        }

        if (paidAt == default)
        {
            throw new InvalidDomainStateException("PaidAt is required.");
        }
        InvoiceId = invoiceId;
        PaymentMethodId = paymentMethodId;
        PaymentStatusId = paymentStatusId;
        Amount = amount;
        PaidAt = paidAt;
    }

    public void Update(Guid invoiceId, Guid paymentMethodId, Guid paymentStatusId, decimal amount, DateTime paidAt)
    {
        if (invoiceId == Guid.Empty)
        {
            throw new InvalidDomainStateException("InvoiceId cannot be empty.");
        }

        if (paymentMethodId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PaymentMethodId cannot be empty.");
        }

        if (paymentStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PaymentStatusId cannot be empty.");
        }

        if (amount < 0)
        {
            throw new InvalidDomainStateException("Amount cannot be negative.");
        }

        if (paidAt == default)
        {
            throw new InvalidDomainStateException("PaidAt is required.");
        }
        InvoiceId = invoiceId;
        PaymentMethodId = paymentMethodId;
        PaymentStatusId = paymentStatusId;
        Amount = amount;
        PaidAt = paidAt;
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


}
