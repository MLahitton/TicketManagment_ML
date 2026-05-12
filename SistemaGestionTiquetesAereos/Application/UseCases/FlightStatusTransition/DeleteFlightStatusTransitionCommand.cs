using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFlightStatusTransitionCommand(Guid Id) : IRequest<bool>;
