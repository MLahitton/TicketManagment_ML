using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteSeasonCommand(Guid Id) : IRequest<bool>;
