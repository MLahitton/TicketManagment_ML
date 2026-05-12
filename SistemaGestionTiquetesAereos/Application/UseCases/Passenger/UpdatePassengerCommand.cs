using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePassengerCommand(Guid Id, Guid PersonId, Guid PassengerTypeId, bool IsActive) : IRequest<bool>;
