using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateInvoiceCommand(Guid Id, Guid ReservationId, string InvoiceNumber, decimal TotalAmount, string Currency, DateTime IssuedAt, bool IsActive) : IRequest<bool>;
