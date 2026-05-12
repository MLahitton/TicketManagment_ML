using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateEmailDomainCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
