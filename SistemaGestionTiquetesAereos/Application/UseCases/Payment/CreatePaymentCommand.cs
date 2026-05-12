using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePaymentCommand(Guid InvoiceId, Guid PaymentMethodId, Guid PaymentStatusId, decimal Amount, DateTime PaidAt) : IRequest<Guid>;
