using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateRegionCommand(string Name, Guid CountryId) : IRequest<Guid>;
