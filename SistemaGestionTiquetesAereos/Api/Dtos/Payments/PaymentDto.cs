namespace AirlineTicketSystem.Api.Dtos.Payments;

public sealed record PaymentDto(Guid Id, Guid InvoiceId, Guid PaymentMethodId, Guid PaymentStatusId, decimal Amount, DateTime PaidAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
