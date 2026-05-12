using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class CabinConfiguration : BaseEntity
{
    public Guid AircraftId { get; private set; }
    public Guid CabinTypeId { get; private set; }
    public int SeatCount { get; private set; }
    public bool IsActive { get; private set; } = true;

    private CabinConfiguration()
    {
    }

    public CabinConfiguration(Guid aircraftId, Guid cabinTypeId, int seatCount)
    {
        if (aircraftId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftId cannot be empty.");
        }

        if (cabinTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CabinTypeId cannot be empty.");
        }

        if (seatCount <= 0)
        {
            throw new InvalidDomainStateException("SeatCount must be greater than zero.");
        }
        AircraftId = aircraftId;
        CabinTypeId = cabinTypeId;
        SeatCount = seatCount;
    }

    public void Update(Guid aircraftId, Guid cabinTypeId, int seatCount)
    {
        if (aircraftId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftId cannot be empty.");
        }

        if (cabinTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CabinTypeId cannot be empty.");
        }

        if (seatCount <= 0)
        {
            throw new InvalidDomainStateException("SeatCount must be greater than zero.");
        }
        AircraftId = aircraftId;
        CabinTypeId = cabinTypeId;
        SeatCount = seatCount;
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


}
