using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateInvoiceHandler : IRequestHandler<UpdateInvoiceCommand, bool>
{
    private readonly IInvoice _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInvoiceHandler(IInvoice repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Invoice", request.Id);
        }

        if (await _repository.ExistsByInvoiceNumberAsync(request.InvoiceNumber, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Invoice with the same InvoiceNumber already exists.");
        }

        entity.Update(request.ReservationId, request.InvoiceNumber, request.TotalAmount, request.Currency, request.IssuedAt);

        if (request.IsActive)
        {
            entity.Activate();
        }
        else
        {
            entity.Deactivate();
        }

        _repository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
