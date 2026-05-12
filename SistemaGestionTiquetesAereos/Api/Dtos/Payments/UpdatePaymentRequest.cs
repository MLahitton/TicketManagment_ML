namespace AirlineTicketSystem.Api.Dtos.Payments;

public sealed record UpdatePaymentRequest(Guid InvoiceId, Guid PaymentMethodId, Guid PaymentStatusId, decimal Amount, DateTime PaidAt, bool IsActive);
