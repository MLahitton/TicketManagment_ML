using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Country : BaseEntity
{
    public string Name { get; private set; }
    public Guid ContinentId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Country()
    {
    }

    public Country(string name, Guid continentId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (continentId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ContinentId cannot be empty.");
        }
        Name = NormalizeName(name);
        ContinentId = continentId;
    }

    public void Update(string name, Guid continentId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (continentId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ContinentId cannot be empty.");
        }
        Name = NormalizeName(name);
        ContinentId = continentId;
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
