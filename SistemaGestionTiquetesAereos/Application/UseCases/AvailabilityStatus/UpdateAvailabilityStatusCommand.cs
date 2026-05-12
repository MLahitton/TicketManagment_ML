using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateAvailabilityStatusCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
