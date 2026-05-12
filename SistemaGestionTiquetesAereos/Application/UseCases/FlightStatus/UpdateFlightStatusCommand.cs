using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateFlightStatusCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
