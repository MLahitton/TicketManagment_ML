using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class RouteStop : BaseEntity
{
    public Guid RouteId { get; private set; }
    public Guid AirportId { get; private set; }
    public int StopOrder { get; private set; }
    public bool IsActive { get; private set; } = true;

    private RouteStop()
    {
    }

    public RouteStop(Guid routeId, Guid airportId, int stopOrder)
    {
        if (routeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RouteId cannot be empty.");
        }

        if (airportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirportId cannot be empty.");
        }

        if (stopOrder <= 0)
        {
            throw new InvalidDomainStateException("StopOrder must be greater than zero.");
        }
        RouteId = routeId;
        AirportId = airportId;
        StopOrder = stopOrder;
    }

    public void Update(Guid routeId, Guid airportId, int stopOrder)
    {
        if (routeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RouteId cannot be empty.");
        }

        if (airportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirportId cannot be empty.");
        }

        if (stopOrder <= 0)
        {
            throw new InvalidDomainStateException("StopOrder must be greater than zero.");
        }
        RouteId = routeId;
        AirportId = airportId;
        StopOrder = stopOrder;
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
