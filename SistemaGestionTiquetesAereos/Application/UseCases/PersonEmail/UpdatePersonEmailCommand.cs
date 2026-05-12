using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePersonEmailCommand(Guid Id, string Email, Guid PersonId, Guid EmailDomainId, bool IsActive) : IRequest<bool>;
