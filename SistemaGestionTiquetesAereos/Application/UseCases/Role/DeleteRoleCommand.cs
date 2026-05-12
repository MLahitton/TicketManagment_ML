using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteRoleCommand(Guid Id) : IRequest<bool>;
