using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteStaffAvailabilityCommand(Guid Id) : IRequest<bool>;
