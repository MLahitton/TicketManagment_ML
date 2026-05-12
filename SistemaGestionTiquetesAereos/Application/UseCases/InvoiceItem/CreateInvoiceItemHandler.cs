using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateInvoiceItemHandler : IRequestHandler<CreateInvoiceItemCommand, Guid>
{
    private readonly IInvoiceItem _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInvoiceItemHandler(IInvoiceItem repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateInvoiceItemCommand request, CancellationToken cancellationToken)
    {


        var entity = new InvoiceItem(request.InvoiceId, request.InvoiceItemTypeId, request.Description, request.Amount);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
