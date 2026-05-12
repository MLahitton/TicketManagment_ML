namespace AirlineTicketSystem.Api.Dtos.Staff;

public sealed record StaffDto(Guid Id, Guid PersonId, Guid StaffPositionId, Guid AirlineId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
