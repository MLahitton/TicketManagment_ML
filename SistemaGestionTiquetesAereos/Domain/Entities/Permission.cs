using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Permission : BaseEntity
{
    public string Name { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Permission()
    {
    }

    public Permission(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 100)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 100.");
        }
        Name = NormalizeName(name);
    }

    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 100)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 100.");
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
