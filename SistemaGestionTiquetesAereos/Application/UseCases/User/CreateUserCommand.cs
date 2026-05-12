using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateUserCommand(Guid PersonId, string UserName, string PasswordHash, Guid RoleId) : IRequest<Guid>;
