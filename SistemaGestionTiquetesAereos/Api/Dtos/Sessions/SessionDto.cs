namespace AirlineTicketSystem.Api.Dtos.Sessions;

public sealed record SessionDto(Guid Id, Guid UserId, string Token, DateTime ExpiresAt, int Status, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
