using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Route : BaseEntity
{
    public string Name { get; private set; }
    public Guid OriginAirportId { get; private set; }
    public Guid DestinationAirportId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Route()
    {
    }

    public Route(string name, Guid originAirportId, Guid destinationAirportId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (originAirportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("OriginAirportId cannot be empty.");
        }

        if (destinationAirportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("DestinationAirportId cannot be empty.");
        }
        Name = NormalizeName(name);
        OriginAirportId = originAirportId;
        DestinationAirportId = destinationAirportId;
    }

    public void Update(string name, Guid originAirportId, Guid destinationAirportId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidDomainStateException("Name is required.");
        }
        if ((name ?? string.Empty).Trim().Length > 120)
        {
            throw new InvalidDomainStateException("Name length cannot exceed 120.");
        }

        if (originAirportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("OriginAirportId cannot be empty.");
        }

        if (destinationAirportId == Guid.Empty)
        {
            throw new InvalidDomainStateException("DestinationAirportId cannot be empty.");
        }
        Name = NormalizeName(name);
        OriginAirportId = originAirportId;
        DestinationAirportId = destinationAirportId;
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

    private static string NormalizeName(string value)
    {
        return value.Trim();
    }
}
