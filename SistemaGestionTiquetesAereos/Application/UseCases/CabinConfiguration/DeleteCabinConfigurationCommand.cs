using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteCabinConfigurationCommand(Guid Id) : IRequest<bool>;
