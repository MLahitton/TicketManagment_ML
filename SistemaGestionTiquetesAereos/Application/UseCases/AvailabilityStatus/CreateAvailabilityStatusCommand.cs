using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAvailabilityStatusCommand(string Name) : IRequest<Guid>;
