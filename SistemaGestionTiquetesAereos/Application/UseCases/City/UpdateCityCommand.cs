using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCityCommand(Guid Id, string Name, Guid RegionId, bool IsActive) : IRequest<bool>;
