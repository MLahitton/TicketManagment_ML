using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class ReservationPassenger : BaseEntity
{
    public Guid ReservationId { get; private set; }
    public Guid PassengerId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ReservationPassenger()
    {
    }

    public ReservationPassenger(Guid reservationId, Guid passengerId)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (passengerId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PassengerId cannot be empty.");
        }
        ReservationId = reservationId;
        PassengerId = passengerId;
    }

    public void Update(Guid reservationId, Guid passengerId)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (passengerId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PassengerId cannot be empty.");
        }
        ReservationId = reservationId;
        PassengerId = passengerId;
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
