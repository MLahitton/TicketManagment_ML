using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateFareCommand(Guid FlightId, Guid CabinTypeId, decimal BasePrice, string Currency) : IRequest<Guid>;
