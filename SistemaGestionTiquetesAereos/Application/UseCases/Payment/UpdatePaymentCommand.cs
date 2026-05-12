using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePaymentCommand(Guid Id, Guid InvoiceId, Guid PaymentMethodId, Guid PaymentStatusId, decimal Amount, DateTime PaidAt, bool IsActive) : IRequest<bool>;
