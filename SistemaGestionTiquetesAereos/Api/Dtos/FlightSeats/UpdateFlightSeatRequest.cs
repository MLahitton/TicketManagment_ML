namespace AirlineTicketSystem.Api.Dtos.FlightSeats;

public sealed record UpdateFlightSeatRequest(Guid FlightId, string SeatNumber, Guid SeatLocationTypeId, Guid AvailabilityStatusId, bool IsActive);
