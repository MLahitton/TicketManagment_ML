using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetInvoiceByIdHandler : IRequestHandler<GetInvoiceByIdQuery, Invoice>
{
    private readonly IInvoice _repository;

    public GetInvoiceByIdHandler(IInvoice repository)
    {
        _repository = repository;
    }

    public async Task<Invoice> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Invoice", request.Id);
        }

        return entity;
    }
}
