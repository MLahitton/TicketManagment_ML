namespace AirlineTicketSystem.Api.Dtos.Staff;

public sealed record UpdateStaffRequest(Guid PersonId, Guid StaffPositionId, Guid AirlineId, bool IsActive);
