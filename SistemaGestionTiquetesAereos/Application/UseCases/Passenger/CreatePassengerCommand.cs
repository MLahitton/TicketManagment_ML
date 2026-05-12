using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePassengerCommand(Guid PersonId, Guid PassengerTypeId) : IRequest<Guid>;
