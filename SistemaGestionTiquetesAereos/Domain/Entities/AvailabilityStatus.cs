using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class AvailabilityStatus : BaseEntity
{
    public string Name { get; private set; }
    public bool IsActive { get; private set; } = true;

    private AvailabilityStatus()
    {
    }

    public AvailabilityStatus(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 60)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 60.");
        }
        Name = NormalizeName(name);
    }

    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 60)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 60.");
        }
        Name = NormalizeName(name);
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
