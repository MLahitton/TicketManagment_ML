using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateRoadTypeCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
