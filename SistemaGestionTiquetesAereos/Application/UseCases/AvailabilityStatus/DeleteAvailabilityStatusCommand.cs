using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteAvailabilityStatusCommand(Guid Id) : IRequest<bool>;
