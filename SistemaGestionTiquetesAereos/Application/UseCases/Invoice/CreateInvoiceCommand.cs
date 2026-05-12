using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateInvoiceCommand(Guid ReservationId, string InvoiceNumber, decimal TotalAmount, string Currency, DateTime IssuedAt) : IRequest<Guid>;
