using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetInvoiceItemTypeByIdHandler : IRequestHandler<GetInvoiceItemTypeByIdQuery, InvoiceItemType>
{
    private readonly IInvoiceItemType _repository;

    public GetInvoiceItemTypeByIdHandler(IInvoiceItemType repository)
    {
        _repository = repository;
    }

    public async Task<InvoiceItemType> Handle(GetInvoiceItemTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("InvoiceItemType", request.Id);
        }

        return entity;
    }
}
