using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class FlightStatusTransition : BaseEntity
{
    public Guid FlightId { get; private set; }
    public Guid FromStatusId { get; private set; }
    public Guid ToStatusId { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private FlightStatusTransition()
    {
    }

    public FlightStatusTransition(Guid flightId, Guid fromStatusId, Guid toStatusId, DateTime changedAt)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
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
        FlightId = flightId;
        FromStatusId = fromStatusId;
        ToStatusId = toStatusId;
        ChangedAt = changedAt;
    }

    public void Update(Guid flightId, Guid fromStatusId, Guid toStatusId, DateTime changedAt)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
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
        FlightId = flightId;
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
