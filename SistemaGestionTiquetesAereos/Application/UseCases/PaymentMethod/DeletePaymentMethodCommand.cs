using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePaymentMethodCommand(Guid Id) : IRequest<bool>;
