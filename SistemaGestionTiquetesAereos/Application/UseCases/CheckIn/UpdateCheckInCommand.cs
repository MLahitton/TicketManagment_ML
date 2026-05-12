using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCheckInCommand(Guid Id, Guid TicketId, Guid CheckInStatusId, DateTime CheckedInAt, bool IsActive) : IRequest<bool>;
