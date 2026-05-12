using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Airport : BaseEntity
{
    public string Name { get; private set; }
    public string IataCode { get; private set; }
    public string IcaoCode { get; private set; }
    public Guid CityId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Airport()
    {
    }

    public Airport(string name, string iataCode, string icaoCode, Guid cityId)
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

        if (string.IsNullOrWhiteSpace(icaoCode))
        {
            throw new InvalidDomainStateException("IcaoCode is required.");
        }
        if ((icaoCode ?? string.Empty).Trim().Length > 4)
        {
            throw new InvalidDomainStateException("IcaoCode length cannot exceed 4.");
        }

        if (cityId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CityId cannot be empty.");
        }
        Name = NormalizeName(name);
        IataCode = NormalizeIataCode(iataCode);
        IcaoCode = NormalizeIcaoCode(icaoCode);
        CityId = cityId;
    }

    public void Update(string name, string iataCode, string icaoCode, Guid cityId)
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

        if (string.IsNullOrWhiteSpace(icaoCode))
        {
            throw new InvalidDomainStateException("IcaoCode is required.");
        }
        if ((icaoCode ?? string.Empty).Trim().Length > 4)
        {
            throw new InvalidDomainStateException("IcaoCode length cannot exceed 4.");
        }

        if (cityId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CityId cannot be empty.");
        }
        Name = NormalizeName(name);
        IataCode = NormalizeIataCode(iataCode);
        IcaoCode = NormalizeIcaoCode(icaoCode);
        CityId = cityId;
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

    private static string NormalizeIcaoCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
