using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateSessionCommand(Guid UserId, string Token, DateTime ExpiresAt, int Status) : IRequest<Guid>;
