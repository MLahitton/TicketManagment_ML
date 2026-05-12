namespace AirlineTicketSystem.Api.Dtos.Addresses;

public sealed record CreateAddressRequest(string Line1, string PostalCode, Guid CityId, Guid RoadTypeId);
