using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateFlightStatusCommand(string Name) : IRequest<Guid>;
