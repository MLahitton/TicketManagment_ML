using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteEmailDomainCommand(Guid Id) : IRequest<bool>;
