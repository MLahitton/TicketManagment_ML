using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePaymentStatusCommand(string Name) : IRequest<Guid>;
