using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetInvoiceItemByIdQuery(Guid Id) : IRequest<InvoiceItem>;
