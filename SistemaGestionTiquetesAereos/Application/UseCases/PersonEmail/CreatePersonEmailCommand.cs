using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePersonEmailCommand(string Email, Guid PersonId, Guid EmailDomainId) : IRequest<Guid>;
