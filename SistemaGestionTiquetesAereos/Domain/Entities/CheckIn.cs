using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class CheckIn : BaseEntity
{
    public Guid TicketId { get; private set; }
    public Guid CheckInStatusId { get; private set; }
    public DateTime CheckedInAt { get; private set; }
    public bool IsActive { get; private set; } = true;

    private CheckIn()
    {
    }

    public CheckIn(Guid ticketId, Guid checkInStatusId, DateTime checkedInAt)
    {
        if (ticketId == Guid.Empty)
        {
            throw new InvalidDomainStateException("TicketId cannot be empty.");
        }

        if (checkInStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CheckInStatusId cannot be empty.");
        }

        if (checkedInAt == default)
        {
            throw new InvalidDomainStateException("CheckedInAt is required.");
        }
        TicketId = ticketId;
        CheckInStatusId = checkInStatusId;
        CheckedInAt = checkedInAt;
    }

    public void Update(Guid ticketId, Guid checkInStatusId, DateTime checkedInAt)
    {
        if (ticketId == Guid.Empty)
        {
            throw new InvalidDomainStateException("TicketId cannot be empty.");
        }

        if (checkInStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("CheckInStatusId cannot be empty.");
        }

        if (checkedInAt == default)
        {
            throw new InvalidDomainStateException("CheckedInAt is required.");
        }
        TicketId = ticketId;
        CheckInStatusId = checkInStatusId;
        CheckedInAt = checkedInAt;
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
