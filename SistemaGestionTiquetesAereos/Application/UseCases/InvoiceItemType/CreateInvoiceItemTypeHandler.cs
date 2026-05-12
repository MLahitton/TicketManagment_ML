using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateInvoiceItemTypeHandler : IRequestHandler<CreateInvoiceItemTypeCommand, Guid>
{
    private readonly IInvoiceItemType _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInvoiceItemTypeHandler(IInvoiceItemType repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateInvoiceItemTypeCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("InvoiceItemType with the same Name already exists.");
        }

        var entity = new InvoiceItemType(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
