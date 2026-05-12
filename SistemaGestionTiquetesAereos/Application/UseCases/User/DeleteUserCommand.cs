using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteUserCommand(Guid Id) : IRequest<bool>;
