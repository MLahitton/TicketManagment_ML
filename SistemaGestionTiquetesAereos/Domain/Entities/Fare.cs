using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Fare : BaseEntity
{
    public Guid FlightId { get; private set; }
    public Guid CabinTypeId { get; private set; }
    public decimal BasePrice { get; private set; }
    public string Currency { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Fare()
    {
    }

    public Fare(Guid flightId, Guid cabinTypeId, decimal basePrice, string currency)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (cabinTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CabinTypeId cannot be empty.");
        }

        if (basePrice < 0)
        {
            throw new InvalidDomainStateException("BasePrice cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidDomainStateException("Currency is required.");
        }
        if ((currency ?? string.Empty).Trim().Length > 3)
        {
            throw new InvalidDomainStateException("Currency length cannot exceed 3.");
        }
        FlightId = flightId;
        CabinTypeId = cabinTypeId;
        BasePrice = basePrice;
        Currency = NormalizeCurrency(currency);
    }

    public void Update(Guid flightId, Guid cabinTypeId, decimal basePrice, string currency)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (cabinTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CabinTypeId cannot be empty.");
        }

        if (basePrice < 0)
        {
            throw new InvalidDomainStateException("BasePrice cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidDomainStateException("Currency is required.");
        }
        if ((currency ?? string.Empty).Trim().Length > 3)
        {
            throw new InvalidDomainStateException("Currency length cannot exceed 3.");
        }
        FlightId = flightId;
        CabinTypeId = cabinTypeId;
        BasePrice = basePrice;
        Currency = NormalizeCurrency(currency);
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

    private static string NormalizeCurrency(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
