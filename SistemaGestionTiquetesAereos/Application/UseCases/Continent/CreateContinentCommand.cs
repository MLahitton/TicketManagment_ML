using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateContinentCommand(string Name) : IRequest<Guid>;
