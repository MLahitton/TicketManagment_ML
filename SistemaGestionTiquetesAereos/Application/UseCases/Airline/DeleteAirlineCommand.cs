using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAirlineCommand(Guid Id) : IRequest<bool>;
