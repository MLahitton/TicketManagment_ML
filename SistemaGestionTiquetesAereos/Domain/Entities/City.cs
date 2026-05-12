using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class City : BaseEntity
{
    public string Name { get; private set; }
    public Guid RegionId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private City()
    {
    }

    public City(string name, Guid regionId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (regionId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RegionId cannot be empty.");
        }
        Name = NormalizeName(name);
        RegionId = regionId;
    }

    public void Update(string name, Guid regionId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (regionId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RegionId cannot be empty.");
        }
        Name = NormalizeName(name);
        RegionId = regionId;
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
