using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class AirportAirline : BaseEntity
{
    public Guid AirportId { get; private set; }
    public Guid AirlineId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private AirportAirline()
    {
    }

    public AirportAirline(Guid airportId, Guid airlineId)
    {
        if (airportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirportId cannot be empty.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }
        AirportId = airportId;
        AirlineId = airlineId;
    }

    public void Update(Guid airportId, Guid airlineId)
    {
        if (airportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirportId cannot be empty.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }
        AirportId = airportId;
        AirlineId = airlineId;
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
