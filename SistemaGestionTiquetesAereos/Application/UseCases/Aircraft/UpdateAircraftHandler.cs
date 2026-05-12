using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAircraftHandler : IRequestHandler<UpdateAircraftCommand, bool>
{
    private readonly IAircraft _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAircraftHandler(IAircraft repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateAircraftCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Aircraft", request.Id);
        }

        if (await _repository.ExistsByTailNumberAsync(request.TailNumber, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Aircraft with the same TailNumber already exists.");
        }

        entity.Update(request.TailNumber, request.AircraftModelId, request.AirlineId, request.Capacity);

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
