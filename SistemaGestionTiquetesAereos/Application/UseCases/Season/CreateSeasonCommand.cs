using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateSeasonCommand(string Name) : IRequest<Guid>;
