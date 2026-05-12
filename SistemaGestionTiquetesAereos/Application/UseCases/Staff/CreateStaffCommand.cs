using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateStaffCommand(Guid PersonId, Guid StaffPositionId, Guid AirlineId) : IRequest<Guid>;
