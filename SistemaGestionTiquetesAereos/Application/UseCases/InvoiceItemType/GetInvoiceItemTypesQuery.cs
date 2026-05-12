using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetInvoiceItemTypesQuery : IRequest<IReadOnlyList<InvoiceItemType>>;
