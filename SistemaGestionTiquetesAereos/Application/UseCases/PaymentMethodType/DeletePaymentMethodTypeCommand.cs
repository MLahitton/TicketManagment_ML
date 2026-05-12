using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePaymentMethodTypeCommand(Guid Id) : IRequest<bool>;
