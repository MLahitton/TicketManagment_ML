using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFlightAssignmentCommand(Guid Id) : IRequest<bool>;
