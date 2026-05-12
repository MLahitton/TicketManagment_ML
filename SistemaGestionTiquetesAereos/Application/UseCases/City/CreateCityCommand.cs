using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCityCommand(string Name, Guid RegionId) : IRequest<Guid>;
