using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCheckInStatusCommand(string Name) : IRequest<Guid>;
