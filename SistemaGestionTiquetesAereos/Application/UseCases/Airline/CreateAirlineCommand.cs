using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateAirlineCommand(string Name, string IataCode) : IRequest<Guid>;
