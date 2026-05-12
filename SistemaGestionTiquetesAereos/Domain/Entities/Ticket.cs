using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Ticket : BaseEntity
{
    public string Code { get; private set; }
    public Guid ReservationId { get; private set; }
    public Guid PassengerId { get; private set; }
    public Guid FlightId { get; private set; }
    public Guid TicketStatusId { get; private set; }
    public DateTime IssuedAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Ticket()
    {
    }

    public Ticket(string code, Guid reservationId, Guid passengerId, Guid flightId, Guid ticketStatusId, DateTime issuedAt)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidDomainStateException("Code is required.");
        }
        if ((code ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("Code length cannot exceed 30.");
        }

        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (passengerId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PassengerId cannot be empty.");
        }

        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (ticketStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("TicketStatusId cannot be empty.");
        }

        if (issuedAt == default)
        {
            throw new InvalidDomainStateException("IssuedAt is required.");
        }
        Code = NormalizeCode(code);
        ReservationId = reservationId;
        PassengerId = passengerId;
        FlightId = flightId;
        TicketStatusId = ticketStatusId;
        IssuedAt = issuedAt;
    }

    public void Update(string code, Guid reservationId, Guid passengerId, Guid flightId, Guid ticketStatusId, DateTime issuedAt)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidDomainStateException("Code is required.");
        }
        if ((code ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("Code length cannot exceed 30.");
        }

        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (passengerId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PassengerId cannot be empty.");
        }

        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (ticketStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("TicketStatusId cannot be empty.");
        }

        if (issuedAt == default)
        {
            throw new InvalidDomainStateException("IssuedAt is required.");
        }
        Code = NormalizeCode(code);
        ReservationId = reservationId;
        PassengerId = passengerId;
        FlightId = flightId;
        TicketStatusId = ticketStatusId;
        IssuedAt = issuedAt;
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

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
