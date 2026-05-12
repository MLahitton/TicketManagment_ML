namespace AirlineTicketSystem.Api.Dtos.Invoices;

public sealed record UpdateInvoiceRequest(Guid ReservationId, string InvoiceNumber, decimal TotalAmount, string Currency, DateTime IssuedAt, bool IsActive);
