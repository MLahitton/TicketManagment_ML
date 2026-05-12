using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCountryCommand(Guid Id) : IRequest<bool>;
