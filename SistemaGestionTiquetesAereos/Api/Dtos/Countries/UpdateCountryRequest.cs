namespace AirlineTicketSystem.Api.Dtos.Countries;

public sealed record UpdateCountryRequest(string Name, Guid ContinentId, bool IsActive);
