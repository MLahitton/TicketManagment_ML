using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Region : BaseEntity
{
    public string Name { get; private set; }
    public Guid CountryId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Region()
    {
    }

    public Region(string name, Guid countryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (countryId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CountryId cannot be empty.");
        }
        Name = NormalizeName(name);
        CountryId = countryId;
    }

    public void Update(string name, Guid countryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (countryId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CountryId cannot be empty.");
        }
        Name = NormalizeName(name);
        CountryId = countryId;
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
}
