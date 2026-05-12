using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAirportAirlineCommand(Guid AirportId, Guid AirlineId) : IRequest<Guid>;
