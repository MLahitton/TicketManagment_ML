namespace AirlineTicketSystem.Api.Dtos.People;

public sealed record CreatePersonRequest(string FirstName, string LastName, string DocumentNumber, Guid DocumentTypeId);
