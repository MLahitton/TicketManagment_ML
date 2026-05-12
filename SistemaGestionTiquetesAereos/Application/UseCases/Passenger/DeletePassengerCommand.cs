using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePassengerCommand(Guid Id) : IRequest<bool>;
