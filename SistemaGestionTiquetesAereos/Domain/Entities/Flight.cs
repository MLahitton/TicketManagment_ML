using AirlineTicketSystem.Domain.Common;
using AirlineTicketSystem.Domain.Exceptions;

namespace AirlineTicketSystem.Domain.Entities;

public sealed class Flight : BaseEntity
{
    public string FlightCode { get; private set; }
    public Guid AirlineId { get; private set; }
    public Guid RouteId { get; private set; }
    public Guid AircraftId { get; private set; }
    public DateTime DepartureDate { get; private set; }
    public DateTime EstimatedArrivalDate { get; private set; }
    public int TotalCapacity { get; private set; }
    public int AvailableSeats { get; private set; }
    public Guid FlightStatusId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Flight()
    {
    }

    public Flight(string flightCode, Guid airlineId, Guid routeId, Guid aircraftId, DateTime departureDate, DateTime estimatedArrivalDate, int totalCapacity, int availableSeats, Guid flightStatusId)
    {
        if (string.IsNullOrWhiteSpace(flightCode))
        {
            throw new InvalidDomainStateException("FlightCode is required.");
        }
        if ((flightCode ?? string.Empty).Trim().Length > 10)
        {
            throw new InvalidDomainStateException("FlightCode length cannot exceed 10.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }

        if (routeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RouteId cannot be empty.");
        }

        if (aircraftId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftId cannot be empty.");
        }

        if (departureDate == default)
        {
            throw new InvalidDomainStateException("DepartureDate is required.");
        }

        if (estimatedArrivalDate == default)
        {
            throw new InvalidDomainStateException("EstimatedArrivalDate is required.");
        }

        if (totalCapacity <= 0)
        {
            throw new InvalidDomainStateException("TotalCapacity must be greater than zero.");
        }

        if (availableSeats <= 0)
        {
            throw new InvalidDomainStateException("AvailableSeats must be greater than zero.");
        }

        if (flightStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightStatusId cannot be empty.");
        }
        FlightCode = NormalizeFlightCode(flightCode);
        AirlineId = airlineId;
        RouteId = routeId;
        AircraftId = aircraftId;
        DepartureDate = departureDate;
        EstimatedArrivalDate = estimatedArrivalDate;
        TotalCapacity = totalCapacity;
        AvailableSeats = availableSeats;
        FlightStatusId = flightStatusId;
    }

    public void Update(string flightCode, Guid airlineId, Guid routeId, Guid aircraftId, DateTime departureDate, DateTime estimatedArrivalDate, int totalCapacity, int availableSeats, Guid flightStatusId)
    {
        if (string.IsNullOrWhiteSpace(flightCode))
        {
            throw new InvalidDomainStateException("FlightCode is required.");
        }
        if ((flightCode ?? string.Empty).Trim().Length > 10)
        {
            throw new InvalidDomainStateException("FlightCode length cannot exceed 10.");
        }

        if (airlineId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AirlineId cannot be empty.");
        }

        if (routeId == Guid.Empty)
        {
            throw new InvalidDomainStateException("RouteId cannot be empty.");
        }

        if (aircraftId == Guid.Empty)
        {
            throw new InvalidDomainStateException("AircraftId cannot be empty.");
        }

        if (departureDate == default)
        {
            throw new InvalidDomainStateException("DepartureDate is required.");
        }

        if (estimatedArrivalDate == default)
        {
            throw new InvalidDomainStateException("EstimatedArrivalDate is required.");
        }

        if (totalCapacity <= 0)
        {
            throw new InvalidDomainStateException("TotalCapacity must be greater than zero.");
        }

        if (availableSeats <= 0)
        {
            throw new InvalidDomainStateException("AvailableSeats must be greater than zero.");
        }

        if (flightStatusId == Guid.Empty)
        {
            throw new InvalidDomainStateException("FlightStatusId cannot be empty.");
        }
        FlightCode = NormalizeFlightCode(flightCode);
        AirlineId = airlineId;
        RouteId = routeId;
        AircraftId = aircraftId;
        DepartureDate = departureDate;
        EstimatedArrivalDate = estimatedArrivalDate;
        TotalCapacity = totalCapacity;
        AvailableSeats = availableSeats;
        FlightStatusId = flightStatusId;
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

    private static string NormalizeFlightCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
