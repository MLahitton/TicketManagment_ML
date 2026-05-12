namespace AirlineTicketSystem.Api.Dtos.CheckIns;

public sealed record CheckInDto(Guid Id, Guid TicketId, Guid CheckInStatusId, DateTime CheckedInAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
