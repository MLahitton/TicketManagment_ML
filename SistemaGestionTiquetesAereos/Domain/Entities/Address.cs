using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Address : BaseEntity
{
    public string Line1 { get; private set; }
    public string PostalCode { get; private set; }
    public Guid CityId { get; private set; }
    public Guid RoadTypeId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Address()
    {
    }

    public Address(string line1, string postalCode, Guid cityId, Guid roadTypeId)
    {
        if (string.IsNullOrWhiteSpace(line1))
        {
            throw new InvalidDomainStateException("Line1 is required.");
        }
        if ((line1 ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("Line1 length cannot exceed 200.");
        }

        if ((postalCode ?? string.Empty).Trim().Length > 20)
        {
            throw new InvalidDomainStateException("PostalCode length cannot exceed 20.");
        }

        if (cityId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CityId cannot be empty.");
        }

        if (roadTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RoadTypeId cannot be empty.");
        }
        Line1 = NormalizeLine1(line1);
        PostalCode = NormalizePostalCode(postalCode);
        CityId = cityId;
        RoadTypeId = roadTypeId;
    }

    public void Update(string line1, string postalCode, Guid cityId, Guid roadTypeId)
    {
        if (string.IsNullOrWhiteSpace(line1))
        {
            throw new InvalidDomainStateException("Line1 is required.");
        }
        if ((line1 ?? string.Empty).Trim().Length > 200)
        {
            throw new InvalidDomainStateException("Line1 length cannot exceed 200.");
        }

        if ((postalCode ?? string.Empty).Trim().Length > 20)
        {
            throw new InvalidDomainStateException("PostalCode length cannot exceed 20.");
        }

        if (cityId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CityId cannot be empty.");
        }

        if (roadTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RoadTypeId cannot be empty.");
        }
        Line1 = NormalizeLine1(line1);
        PostalCode = NormalizePostalCode(postalCode);
        CityId = cityId;
        RoadTypeId = roadTypeId;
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

    private static string NormalizeLine1(string value)
    {
        return value.Trim();
    }

    private static string NormalizePostalCode(string value)
    {
        return value?.Trim() ?? string.Empty;
    }
}
