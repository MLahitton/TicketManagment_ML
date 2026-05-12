using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePaymentStatusCommand(Guid Id) : IRequest<bool>;
