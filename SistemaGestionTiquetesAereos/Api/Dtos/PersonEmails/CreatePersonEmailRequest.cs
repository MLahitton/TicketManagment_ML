namespace AirlineTicketSystem.Api.Dtos.PersonEmails;

public sealed record CreatePersonEmailRequest(string Email, Guid PersonId, Guid EmailDomainId);
