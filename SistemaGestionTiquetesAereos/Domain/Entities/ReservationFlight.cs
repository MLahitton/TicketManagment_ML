using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class ReservationFlight : BaseEntity
{
    public Guid ReservationId { get; private set; }
    public Guid FlightId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ReservationFlight()
    {
    }

    public ReservationFlight(Guid reservationId, Guid flightId)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }
        ReservationId = reservationId;
        FlightId = flightId;
    }

    public void Update(Guid reservationId, Guid flightId)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }
        ReservationId = reservationId;
        FlightId = flightId;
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
