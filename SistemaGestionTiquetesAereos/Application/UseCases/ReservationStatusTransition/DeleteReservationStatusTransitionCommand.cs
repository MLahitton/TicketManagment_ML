using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteReservationStatusTransitionCommand(Guid Id) : IRequest<bool>;
