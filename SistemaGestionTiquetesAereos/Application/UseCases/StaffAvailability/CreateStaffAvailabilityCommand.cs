using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateStaffAvailabilityCommand(Guid StaffId, Guid AvailabilityStatusId, DateTime AvailableFrom, DateTime? AvailableTo) : IRequest<Guid>;
