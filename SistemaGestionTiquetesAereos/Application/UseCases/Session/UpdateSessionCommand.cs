using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateSessionCommand(Guid Id, Guid UserId, string Token, DateTime ExpiresAt, int Status, bool IsActive) : IRequest<bool>;
