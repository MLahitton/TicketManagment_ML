using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class StaffAvailability : BaseEntity
{
    public Guid StaffId { get; private set; }
    public Guid AvailabilityStatusId { get; private set; }
    public DateTime AvailableFrom { get; private set; }
    public DateTime? AvailableTo { get; private set; }
    public bool IsActive { get; private set; } = true;

    private StaffAvailability()
    {
    }

    public StaffAvailability(Guid staffId, Guid availabilityStatusId, DateTime availableFrom, DateTime? availableTo)
    {
        if (staffId == Guid.Empty)
        {
            throw new InvalidDomainStateException("StaffId cannot be empty.");
        }

        if (availabilityStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AvailabilityStatusId cannot be empty.");
        }

        if (availableFrom == default)
        {
            throw new InvalidDomainStateException("AvailableFrom is required.");
        }
        StaffId = staffId;
        AvailabilityStatusId = availabilityStatusId;
        AvailableFrom = availableFrom;
        AvailableTo = availableTo;
    }

    public void Update(Guid staffId, Guid availabilityStatusId, DateTime availableFrom, DateTime? availableTo)
    {
        if (staffId == Guid.Empty)
        {
            throw new InvalidDomainStateException("StaffId cannot be empty.");
        }

        if (availabilityStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AvailabilityStatusId cannot be empty.");
        }

        if (availableFrom == default)
        {
            throw new InvalidDomainStateException("AvailableFrom is required.");
        }
        StaffId = staffId;
        AvailabilityStatusId = availabilityStatusId;
        AvailableFrom = availableFrom;
        AvailableTo = availableTo;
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
