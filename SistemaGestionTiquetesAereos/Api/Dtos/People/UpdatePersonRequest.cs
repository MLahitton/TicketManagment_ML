namespace AirlineTicketSystem.Api.Dtos.People;

public sealed record UpdatePersonRequest(string FirstName, string LastName, string DocumentNumber, Guid DocumentTypeId, bool IsActive);
