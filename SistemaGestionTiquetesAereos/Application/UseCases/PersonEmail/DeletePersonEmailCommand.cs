using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePersonEmailCommand(Guid Id) : IRequest<bool>;
