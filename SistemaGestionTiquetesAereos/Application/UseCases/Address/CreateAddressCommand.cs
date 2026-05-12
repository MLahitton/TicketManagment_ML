using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAddressCommand(string Line1, string PostalCode, Guid CityId, Guid RoadTypeId) : IRequest<Guid>;
