using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateReservationStatusCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
