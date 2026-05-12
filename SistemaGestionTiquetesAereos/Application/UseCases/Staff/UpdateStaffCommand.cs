using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateStaffCommand(Guid Id, Guid PersonId, Guid StaffPositionId, Guid AirlineId, bool IsActive) : IRequest<bool>;
