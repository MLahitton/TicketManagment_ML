using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Airline : BaseEntity
{
    public string Name { get; private set; }
    public string IataCode { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Airline()
    {
    }

    public Airline(string name, string iataCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 150)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 150.");
        }

        if (string.IsNullOrWhiteSpace(iataCode))
        {
            throw new InvalidDomainStateException("IataCode is required.");
        }
        if ((iataCode ?? string.Empty).Trim().Length > 3)
        {
            throw new InvalidDomainStateException("IataCode length cannot exceed 3.");
        }
        Name = NormalizeName(name);
        IataCode = NormalizeIataCode(iataCode);
    }

    public void Update(string name, string iataCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 150)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 150.");
        }

        if (string.IsNullOrWhiteSpace(iataCode))
        {
            throw new InvalidDomainStateException("IataCode is required.");
        }
        if ((iataCode ?? string.Empty).Trim().Length > 3)
        {
            throw new InvalidDomainStateException("IataCode length cannot exceed 3.");
        }
        Name = NormalizeName(name);
        IataCode = NormalizeIataCode(iataCode);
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

    private static string NormalizeName(string value)
    {
        return value.Trim();
    }

    private static string NormalizeIataCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
