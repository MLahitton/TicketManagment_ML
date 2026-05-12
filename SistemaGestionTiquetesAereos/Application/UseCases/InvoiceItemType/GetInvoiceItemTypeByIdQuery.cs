using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetInvoiceItemTypeByIdQuery(Guid Id) : IRequest<InvoiceItemType>;
