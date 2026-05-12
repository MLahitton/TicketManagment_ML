using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAirportCommand(Guid Id) : IRequest<bool>;
