namespace AirlineTicketSystem.Api.Dtos.Invoices;

public sealed record InvoiceDto(Guid Id, Guid ReservationId, string InvoiceNumber, decimal TotalAmount, string Currency, DateTime IssuedAt, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
