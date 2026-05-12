namespace AirlineTicketSystem.Api.Dtos.PersonEmails;

public sealed record UpdatePersonEmailRequest(string Email, Guid PersonId, Guid EmailDomainId, bool IsActive);
