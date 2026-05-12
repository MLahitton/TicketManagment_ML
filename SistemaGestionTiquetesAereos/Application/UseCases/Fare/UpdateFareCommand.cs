using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateFareCommand(Guid Id, Guid FlightId, Guid CabinTypeId, decimal BasePrice, string Currency, bool IsActive) : IRequest<bool>;
