using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteReservationStatusCommand(Guid Id) : IRequest<bool>;
