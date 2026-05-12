using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateClientCommand(Guid Id, Guid PersonId, bool IsActive) : IRequest<bool>;
