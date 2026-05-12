using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, Guid>
{
    private readonly IPayment _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentHandler(IPayment repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {


        var entity = new Payment(request.InvoiceId, request.PaymentMethodId, request.PaymentStatusId, request.Amount, request.PaidAt);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
