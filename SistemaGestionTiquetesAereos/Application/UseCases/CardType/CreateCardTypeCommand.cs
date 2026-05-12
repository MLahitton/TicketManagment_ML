using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateCardTypeCommand(string Name) : IRequest<Guid>;
