using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class ReservationStatusTransition : BaseEntity
{
    public Guid ReservationId { get; private set; }
    public Guid FromStatusId { get; private set; }
    public Guid ToStatusId { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ReservationStatusTransition()
    {
    }

    public ReservationStatusTransition(Guid reservationId, Guid fromStatusId, Guid toStatusId, DateTime changedAt)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (fromStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FromStatusId cannot be empty.");
        }

        if (toStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ToStatusId cannot be empty.");
        }

        if (changedAt == default)
        {
            throw new InvalidDomainStateException("ChangedAt is required.");
        }
        ReservationId = reservationId;
        FromStatusId = fromStatusId;
        ToStatusId = toStatusId;
        ChangedAt = changedAt;
    }

    public void Update(Guid reservationId, Guid fromStatusId, Guid toStatusId, DateTime changedAt)
    {
        if (reservationId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ReservationId cannot be empty.");
        }

        if (fromStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FromStatusId cannot be empty.");
        }

        if (toStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("ToStatusId cannot be empty.");
        }

        if (changedAt == default)
        {
            throw new InvalidDomainStateException("ChangedAt is required.");
        }
        ReservationId = reservationId;
        FromStatusId = fromStatusId;
        ToStatusId = toStatusId;
        ChangedAt = changedAt;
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
