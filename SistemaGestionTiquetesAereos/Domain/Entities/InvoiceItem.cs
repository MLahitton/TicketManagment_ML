using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class InvoiceItem : BaseEntity
{
    public Guid InvoiceId { get; private set; }
    public Guid InvoiceItemTypeId { get; private set; }
    public string Description { get; private set; }
    public decimal Amount { get; private set; }
    public bool IsActive { get; private set; } = true;

    private InvoiceItem()
    {
    }

    public InvoiceItem(Guid invoiceId, Guid invoiceItemTypeId, string description, decimal amount)
    {
        if (invoiceId == Guid.Empty)
        {
            throw new InvalidDomainStateException("InvoiceId cannot be empty.");
        }

        if (invoiceItemTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("InvoiceItemTypeId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidDomainStateException("Description is required.");
        }
        if ((description ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("Description length cannot exceed 200.");
        }

        if (amount < 0)
        {
            throw new InvalidDomainStateException("Amount cannot be negative.");
        }
        InvoiceId = invoiceId;
        InvoiceItemTypeId = invoiceItemTypeId;
        Description = NormalizeDescription(description);
        Amount = amount;
    }

    public void Update(Guid invoiceId, Guid invoiceItemTypeId, string description, decimal amount)
    {
        if (invoiceId == Guid.Empty)
        {
            throw new InvalidDomainStateException("InvoiceId cannot be empty.");
        }

        if (invoiceItemTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("InvoiceItemTypeId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidDomainStateException("Description is required.");
        }
        if ((description ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("Description length cannot exceed 200.");
        }

        if (amount < 0)
        {
            throw new InvalidDomainStateException("Amount cannot be negative.");
        }
        InvoiceId = invoiceId;
        InvoiceItemTypeId = invoiceItemTypeId;
        Description = NormalizeDescription(description);
        Amount = amount;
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

    private static string NormalizeDescription(string value)
    {
        return value.Trim();
    }
}
