using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Passenger : BaseEntity
{
    public Guid PersonId { get; private set; }
    public Guid PassengerTypeId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Passenger()
    {
    }

    public Passenger(Guid personId, Guid passengerTypeId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (passengerTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PassengerTypeId cannot be empty.");
        }
        PersonId = personId;
        PassengerTypeId = passengerTypeId;
    }

    public void Update(Guid personId, Guid passengerTypeId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }

        if (passengerTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PassengerTypeId cannot be empty.");
        }
        PersonId = personId;
        PassengerTypeId = passengerTypeId;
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
