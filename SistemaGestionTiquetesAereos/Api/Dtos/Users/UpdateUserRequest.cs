namespace AirlineTicketSystem.Api.Dtos.Users;

public sealed record UpdateUserRequest(Guid PersonId, string UserName, string PasswordHash, Guid RoleId, bool IsActive);
