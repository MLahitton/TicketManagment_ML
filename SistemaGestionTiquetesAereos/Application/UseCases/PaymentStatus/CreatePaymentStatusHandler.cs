using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreatePaymentStatusHandler : IRequestHandler<CreatePaymentStatusCommand, Guid>
{
    private readonly IPaymentStatus _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentStatusHandler(IPaymentStatus repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreatePaymentStatusCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("PaymentStatus with the same Name already exists.");
        }

        var entity = new PaymentStatus(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
