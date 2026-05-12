using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetInvoiceItemByIdHandler : IRequestHandler<GetInvoiceItemByIdQuery, InvoiceItem>
{
    private readonly IInvoiceItem _repository;

    public GetInvoiceItemByIdHandler(IInvoiceItem repository)
    {
        _repository = repository;
    }

    public async Task<InvoiceItem> Handle(GetInvoiceItemByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("InvoiceItem", request.Id);
        }

        return entity;
    }
}
