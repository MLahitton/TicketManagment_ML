using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteReservationCommand(Guid Id) : IRequest<bool>;
