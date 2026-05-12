using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdatePaymentMethodHandler : IRequestHandler<UpdatePaymentMethodCommand, bool>
{
    private readonly IPaymentMethod _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePaymentMethodHandler(IPaymentMethod repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdatePaymentMethodCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PaymentMethod", request.Id);
        }



        entity.Update(request.ClientId, request.PaymentMethodTypeId, request.CardIssuerId, request.CardTypeId, request.LastFour);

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
