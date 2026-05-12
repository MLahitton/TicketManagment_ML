using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAirportAirlineCommand(Guid Id) : IRequest<bool>;
