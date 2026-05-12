using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFlightRoleCommand(Guid Id) : IRequest<bool>;
