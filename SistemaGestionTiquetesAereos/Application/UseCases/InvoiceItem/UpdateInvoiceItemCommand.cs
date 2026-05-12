using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateInvoiceItemCommand(Guid Id, Guid InvoiceId, Guid InvoiceItemTypeId, string Description, decimal Amount, bool IsActive) : IRequest<bool>;
