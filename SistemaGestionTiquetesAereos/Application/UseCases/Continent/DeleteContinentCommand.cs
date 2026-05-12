using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteContinentCommand(Guid Id) : IRequest<bool>;
