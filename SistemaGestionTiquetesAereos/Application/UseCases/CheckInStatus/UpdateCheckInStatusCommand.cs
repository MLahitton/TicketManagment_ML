using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCheckInStatusCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
