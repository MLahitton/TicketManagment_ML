using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAddressCommand(Guid Id) : IRequest<bool>;
