using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentMethodTypeHandler : IRequestHandler<CreatePaymentMethodTypeCommand, Guid>
{
    private readonly IPaymentMethodType _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentMethodTypeHandler(IPaymentMethodType repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePaymentMethodTypeCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("PaymentMethodType with the same Name already exists.");
        }

        var entity = new PaymentMethodType(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
