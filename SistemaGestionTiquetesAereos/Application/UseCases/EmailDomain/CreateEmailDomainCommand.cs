using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateEmailDomainCommand(string Name) : IRequest<Guid>;
