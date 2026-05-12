using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateSeatLocationTypeCommand(string Name) : IRequest<Guid>;
