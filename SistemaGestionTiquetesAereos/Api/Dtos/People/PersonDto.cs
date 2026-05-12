namespace AirlineTicketSystem.Api.Dtos.People;

public sealed record PersonDto(Guid Id, string FirstName, string LastName, string DocumentNumber, Guid DocumentTypeId, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
