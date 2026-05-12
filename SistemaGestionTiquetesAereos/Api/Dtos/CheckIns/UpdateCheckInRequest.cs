namespace AirlineTicketSystem.Api.Dtos.CheckIns;

public sealed record UpdateCheckInRequest(Guid TicketId, Guid CheckInStatusId, DateTime CheckedInAt, bool IsActive);
