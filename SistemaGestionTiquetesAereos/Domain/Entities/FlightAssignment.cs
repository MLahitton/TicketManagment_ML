using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class FlightAssignment : BaseEntity
{
    public Guid FlightId { get; private set; }
    public Guid StaffId { get; private set; }
    public Guid FlightRoleId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private FlightAssignment()
    {
    }

    public FlightAssignment(Guid flightId, Guid staffId, Guid flightRoleId)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (staffId == Guid.Empty)
        {
            throw new InvalidDomainStateException("StaffId cannot be empty.");
        }

        if (flightRoleId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightRoleId cannot be empty.");
        }
        FlightId = flightId;
        StaffId = staffId;
        FlightRoleId = flightRoleId;
    }

    public void Update(Guid flightId, Guid staffId, Guid flightRoleId)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (staffId == Guid.Empty)
        {
            throw new InvalidDomainStateException("StaffId cannot be empty.");
        }

        if (flightRoleId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightRoleId cannot be empty.");
        }
        FlightId = flightId;
        StaffId = staffId;
        FlightRoleId = flightRoleId;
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
