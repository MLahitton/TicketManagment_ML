using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Aircraft : BaseEntity
{
    public string TailNumber { get; private set; }
    public Guid AircraftModelId { get; private set; }
    public Guid AirlineId { get; private set; }
    public int Capacity { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Aircraft()
    {
    }

    public Aircraft(string tailNumber, Guid aircraftModelId, Guid airlineId, int capacity)
    {
        if (string.IsNullOrWhiteSpace(tailNumber))
        {
            throw new InvalidDomainStateException("TailNumber is required.");
        }
        if ((tailNumber ?? string.Empty).Trim().Length > 20)
        {
            throw new InvalidDomainStateException("TailNumber length cannot exceed 20.");
        }

        if (aircraftModelId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftModelId cannot be empty.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }

        if (capacity <= 0)
        {
            throw new InvalidDomainStateException("Capacity must be greater than zero.");
        }
        TailNumber = NormalizeTailNumber(tailNumber);
        AircraftModelId = aircraftModelId;
        AirlineId = airlineId;
        Capacity = capacity;
    }

    public void Update(string tailNumber, Guid aircraftModelId, Guid airlineId, int capacity)
    {
        if (string.IsNullOrWhiteSpace(tailNumber))
        {
            throw new InvalidDomainStateException("TailNumber is required.");
        }
        if ((tailNumber ?? string.Empty).Trim().Length > 20)
        {
            throw new InvalidDomainStateException("TailNumber length cannot exceed 20.");
        }

        if (aircraftModelId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftModelId cannot be empty.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }

        if (capacity <= 0)
        {
            throw new InvalidDomainStateException("Capacity must be greater than zero.");
        }
        TailNumber = NormalizeTailNumber(tailNumber);
        AircraftModelId = aircraftModelId;
        AirlineId = airlineId;
        Capacity = capacity;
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

    private static string NormalizeTailNumber(string value)
    {
        return value.Trim();
    }
}
