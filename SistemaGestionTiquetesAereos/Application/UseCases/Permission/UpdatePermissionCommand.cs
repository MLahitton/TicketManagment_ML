using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePermissionCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
