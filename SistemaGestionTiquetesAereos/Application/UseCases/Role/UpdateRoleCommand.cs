using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateRoleCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
