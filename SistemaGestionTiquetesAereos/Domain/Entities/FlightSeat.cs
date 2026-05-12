using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class FlightSeat : BaseEntity
{
    public Guid FlightId { get; private set; }
    public string SeatNumber { get; private set; }
    public Guid SeatLocationTypeId { get; private set; }
    public Guid AvailabilityStatusId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private FlightSeat()
    {
    }

    public FlightSeat(Guid flightId, string seatNumber, Guid seatLocationTypeId, Guid availabilityStatusId)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(seatNumber))
        {
            throw new InvalidDomainStateException("SeatNumber is required.");
        }
        if ((seatNumber ?? string.Empty).Trim().Length > 10)
        {
            throw new InvalidDomainStateException("SeatNumber length cannot exceed 10.");
        }

        if (seatLocationTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("SeatLocationTypeId cannot be empty.");
        }

        if (availabilityStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AvailabilityStatusId cannot be empty.");
        }
        FlightId = flightId;
        SeatNumber = NormalizeSeatNumber(seatNumber);
        SeatLocationTypeId = seatLocationTypeId;
        AvailabilityStatusId = availabilityStatusId;
    }

    public void Update(Guid flightId, string seatNumber, Guid seatLocationTypeId, Guid availabilityStatusId)
    {
        if (flightId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightId cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(seatNumber))
        {
            throw new InvalidDomainStateException("SeatNumber is required.");
        }
        if ((seatNumber ?? string.Empty).Trim().Length > 10)
        {
            throw new InvalidDomainStateException("SeatNumber length cannot exceed 10.");
        }

        if (seatLocationTypeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("SeatLocationTypeId cannot be empty.");
        }

        if (availabilityStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AvailabilityStatusId cannot be empty.");
        }
        FlightId = flightId;
        SeatNumber = NormalizeSeatNumber(seatNumber);
        SeatLocationTypeId = seatLocationTypeId;
        AvailabilityStatusId = availabilityStatusId;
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

    private static string NormalizeSeatNumber(string value)
    {
        return value.Trim();
    }
}
