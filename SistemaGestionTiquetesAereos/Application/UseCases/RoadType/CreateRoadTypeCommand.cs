using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateRoadTypeCommand(string Name) : IRequest<Guid>;
