using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCheckInCommand(Guid TicketId, Guid CheckInStatusId, DateTime CheckedInAt) : IRequest<Guid>;
