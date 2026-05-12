using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateFlightAssignmentCommand(Guid FlightId, Guid StaffId, Guid FlightRoleId) : IRequest<Guid>;
