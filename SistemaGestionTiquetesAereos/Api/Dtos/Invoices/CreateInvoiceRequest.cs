namespace AirlineTicketSystem.Api.Dtos.Invoices;

public sealed record CreateInvoiceRequest(Guid ReservationId, string InvoiceNumber, decimal TotalAmount, string Currency, DateTime IssuedAt);
