using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateSeasonCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
