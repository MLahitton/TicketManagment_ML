using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateTicketStatusCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
