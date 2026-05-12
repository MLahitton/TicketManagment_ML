using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentMethodHandler : IRequestHandler<CreatePaymentMethodCommand, Guid>
{
    private readonly IPaymentMethod _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentMethodHandler(IPaymentMethod repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePaymentMethodCommand request, CancellationToken cancellationToken)
    {


        var entity = new PaymentMethod(request.ClientId, request.PaymentMethodTypeId, request.CardIssuerId, request.CardTypeId, request.LastFour);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
