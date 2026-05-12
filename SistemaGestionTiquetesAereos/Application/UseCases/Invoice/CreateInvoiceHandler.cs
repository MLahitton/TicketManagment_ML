using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateInvoiceHandler : IRequestHandler<CreateInvoiceCommand, Guid>
{
    private readonly IInvoice _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInvoiceHandler(IInvoice repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByInvoiceNumberAsync(request.InvoiceNumber, null, cancellationToken))
        {
            throw new DuplicateEntityException("Invoice with the same InvoiceNumber already exists.");
        }

        var entity = new Invoice(request.ReservationId, request.InvoiceNumber, request.TotalAmount, request.Currency, request.IssuedAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
