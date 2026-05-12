using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFlightStatusCommand(Guid Id) : IRequest<bool>;
