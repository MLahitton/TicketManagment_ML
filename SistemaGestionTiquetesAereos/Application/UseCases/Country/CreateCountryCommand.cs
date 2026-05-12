using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCountryCommand(string Name, Guid ContinentId) : IRequest<Guid>;
