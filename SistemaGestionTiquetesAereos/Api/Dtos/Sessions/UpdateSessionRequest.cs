namespace AirlineTicketSystem.Api.Dtos.Sessions;

public sealed record UpdateSessionRequest(Guid UserId, string Token, DateTime ExpiresAt, int Status, bool IsActive);
