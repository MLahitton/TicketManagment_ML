using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePaymentHandler : IRequestHandler<UpdatePaymentCommand, bool>
{
    private readonly IPayment _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePaymentHandler(IPayment repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePaymentCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Payment", request.Id);
        }



        entity.Update(request.InvoiceId, request.PaymentMethodId, request.PaymentStatusId, request.Amount, request.PaidAt);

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
