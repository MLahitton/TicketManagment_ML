using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Client : BaseEntity
{
    public Guid PersonId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Client()
    {
    }

    public Client(Guid personId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }
        PersonId = personId;
    }

    public void Update(Guid personId)
    {
        if (personId == Guid.Empty)
        {
            throw new InvalidDomainStateException("PersonId cannot be empty.");
        }
        PersonId = personId;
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
