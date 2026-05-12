namespace AirlineTicketSystem.Api.Dtos.Users;

public sealed record CreateUserRequest(Guid PersonId, string UserName, string PasswordHash, Guid RoleId);
