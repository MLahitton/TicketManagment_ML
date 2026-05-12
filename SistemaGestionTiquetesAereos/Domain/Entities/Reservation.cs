using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Reservation : BaseEntity
{
    public string Code { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid ReservationStatusId { get; private set; }
    public DateTime ReservedAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Reservation()
    {
    }

    public Reservation(string code, Guid clientId, Guid reservationStatusId, DateTime reservedAt)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidDomainStateException("Code is required.");
        }
        if ((code ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("Code length cannot exceed 30.");
        }

        if (clientId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ClientId cannot be empty.");
        }

        if (reservationStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationStatusId cannot be empty.");
        }

        if (reservedAt == default)
        {
            throw new InvalidDomainStateException("ReservedAt is required.");
        }
        Code = NormalizeCode(code);
        ClientId = clientId;
        ReservationStatusId = reservationStatusId;
        ReservedAt = reservedAt;
    }

    public void Update(string code, Guid clientId, Guid reservationStatusId, DateTime reservedAt)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidDomainStateException("Code is required.");
        }
        if ((code ?? string.Empty).Trim().Length > 30)
        {
            throw new InvalidDomainStateException("Code length cannot exceed 30.");
        }

        if (clientId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ClientId cannot be empty.");
        }

        if (reservationStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationStatusId cannot be empty.");
        }

        if (reservedAt == default)
        {
            throw new InvalidDomainStateException("ReservedAt is required.");
        }
        Code = NormalizeCode(code);
        ClientId = clientId;
        ReservationStatusId = reservationStatusId;
        ReservedAt = reservedAt;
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
