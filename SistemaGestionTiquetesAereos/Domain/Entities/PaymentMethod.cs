using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class PaymentMethod : BaseEntity
{
    public Guid ClientId { get; private set; }
    public Guid PaymentMethodTypeId { get; private set; }
    public Guid? CardIssuerId { get; private set; }
    public Guid? CardTypeId { get; private set; }
    public string LastFour { get; private set; }
    public bool IsActive { get; private set; } = true;

    private PaymentMethod()
    {
    }

    public PaymentMethod(Guid clientId, Guid paymentMethodTypeId, Guid? cardIssuerId, Guid? cardTypeId, string lastFour)
    {
        if (clientId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ClientId cannot be empty.");
        }

        if (paymentMethodTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PaymentMethodTypeId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(lastFour))
        {
            throw new InvalidDomainStateException("LastFour is required.");
        }
        if ((lastFour ?? string.Empty).Trim().Length > 4)
        {
            throw new InvalidDomainStateException("LastFour length cannot exceed 4.");
        }
        ClientId = clientId;
        PaymentMethodTypeId = paymentMethodTypeId;
        CardIssuerId = cardIssuerId;
        CardTypeId = cardTypeId;
        LastFour = NormalizeLastFour(lastFour);
    }

    public void Update(Guid clientId, Guid paymentMethodTypeId, Guid? cardIssuerId, Guid? cardTypeId, string lastFour)
    {
        if (clientId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ClientId cannot be empty.");
        }

        if (paymentMethodTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PaymentMethodTypeId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(lastFour))
        {
            throw new InvalidDomainStateException("LastFour is required.");
        }
        if ((lastFour ?? string.Empty).Trim().Length > 4)
        {
            throw new InvalidDomainStateException("LastFour length cannot exceed 4.");
        }
        ClientId = clientId;
        PaymentMethodTypeId = paymentMethodTypeId;
        CardIssuerId = cardIssuerId;
        CardTypeId = cardTypeId;
        LastFour = NormalizeLastFour(lastFour);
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

    private static string NormalizeLastFour(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
