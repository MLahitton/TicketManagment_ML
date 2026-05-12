using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class AircraftModel : BaseEntity
{
    public string Name { get; private set; }
    public Guid AircraftManufacturerId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private AircraftModel()
    {
    }

    public AircraftModel(string name, Guid aircraftManufacturerId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (aircraftManufacturerId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftManufacturerId cannot be empty.");
        }
        Name = NormalizeName(name);
        AircraftManufacturerId = aircraftManufacturerId;
    }

    public void Update(string name, Guid aircraftManufacturerId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (aircraftManufacturerId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftManufacturerId cannot be empty.");
        }
        Name = NormalizeName(name);
        AircraftManufacturerId = aircraftManufacturerId;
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
