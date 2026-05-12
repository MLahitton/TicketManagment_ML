using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateUserCommand(Guid Id, Guid PersonId, string UserName, string PasswordHash, Guid RoleId, bool IsActive) : IRequest<bool>;
