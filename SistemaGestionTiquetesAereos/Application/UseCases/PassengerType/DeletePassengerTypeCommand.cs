using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePassengerTypeCommand(Guid Id) : IRequest<bool>;
