using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePermissionCommand(Guid Id) : IRequest<bool>;
