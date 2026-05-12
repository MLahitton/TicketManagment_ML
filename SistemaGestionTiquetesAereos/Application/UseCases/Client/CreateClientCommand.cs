using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateClientCommand(Guid PersonId) : IRequest<Guid>;
