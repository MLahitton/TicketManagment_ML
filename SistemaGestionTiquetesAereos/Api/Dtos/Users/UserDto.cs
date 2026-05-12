namespace AirlineTicketSystem.Api.Dtos.Users;

public sealed record UserDto(Guid Id, Guid PersonId, string UserName, string PasswordHash, Guid RoleId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
