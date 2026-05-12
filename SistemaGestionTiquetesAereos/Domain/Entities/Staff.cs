using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Staff : BaseEntity
{
    public Guid PersonId { get; private set; }
    public Guid StaffPositionId { get; private set; }
    public Guid AirlineId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Staff()
    {
    }

    public Staff(Guid personId, Guid staffPositionId, Guid airlineId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (staffPositionId == Guid.Empty)
        {
            throw new InvalidDomainStateException("StaffPositionId cannot be empty.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }
        PersonId = personId;
        StaffPositionId = staffPositionId;
        AirlineId = airlineId;
    }

    public void Update(Guid personId, Guid staffPositionId, Guid airlineId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (staffPositionId == Guid.Empty)
        {
            throw new InvalidDomainStateException("StaffPositionId cannot be empty.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }
        PersonId = personId;
        StaffPositionId = staffPositionId;
        AirlineId = airlineId;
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
