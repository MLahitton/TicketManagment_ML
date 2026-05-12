using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAvailabilityStatusHandler : IRequestHandler<CreateAvailabilityStatusCommand, Guid>
{
    private readonly IAvailabilityStatus _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAvailabilityStatusHandler(IAvailabilityStatus repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAvailabilityStatusCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByNameAsync(request.Name, null, cancellationToken))
        {
            throw new DuplicateEntityException("AvailabilityStatus with the same Name already exists.");
        }

        var entity = new AvailabilityStatus(request.Name);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
