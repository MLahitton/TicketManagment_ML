using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePersonCommand(Guid Id) : IRequest<bool>;
