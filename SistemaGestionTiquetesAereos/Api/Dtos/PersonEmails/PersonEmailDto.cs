namespace AirlineTicketSystem.Api.Dtos.PersonEmails;

public sealed record PersonEmailDto(Guid Id, string Email, Guid PersonId, Guid EmailDomainId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
