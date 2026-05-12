using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteFareCommand(Guid Id) : IRequest<bool>;
