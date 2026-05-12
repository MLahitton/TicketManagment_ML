using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateAircraftHandler : IRequestHandler<CreateAircraftCommand, Guid>
{
    private readonly IAircraft _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAircraftHandler(IAircraft repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAircraftCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByTailNumberAsync(request.TailNumber, null, cancellationToken))
        {
            throw new DuplicateEntityException("Aircraft with the same TailNumber already exists.");
        }

        var entity = new Aircraft(request.TailNumber, request.AircraftModelId, request.AirlineId, request.Capacity);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
