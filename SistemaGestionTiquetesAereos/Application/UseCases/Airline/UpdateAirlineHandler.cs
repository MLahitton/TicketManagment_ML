using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAirlineHandler : IRequestHandler<UpdateAirlineCommand, bool>
{
    private readonly IAirline _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAirlineHandler(IAirline repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateAirlineCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Airline", request.Id);
        }

        if (await _repository.ExistsByNameAsync(request.Name, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Airline with the same Name already exists.");
        }

        if (await _repository.ExistsByIataCodeAsync(request.IataCode, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Airline with the same IataCode already exists.");
        }

        entity.Update(request.Name, request.IataCode);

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
