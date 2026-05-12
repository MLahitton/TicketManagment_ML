namespace AirlineTicketSystem.Api.Dtos.Addresses;

public sealed record UpdateAddressRequest(string Line1, string PostalCode, Guid CityId, Guid RoadTypeId, bool IsActive);
