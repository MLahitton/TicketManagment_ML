using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCityCommand(Guid Id) : IRequest<bool>;
