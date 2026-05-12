using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateAirportHandler : IRequestHandler<UpdateAirportCommand, bool>
{
    private readonly IAirport _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAirportHandler(IAirport repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateAirportCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Airport", request.Id);
        }

        if (await _repository.ExistsByIataCodeAsync(request.IataCode, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Airport with the same IataCode already exists.");
        }

        if (await _repository.ExistsByIcaoCodeAsync(request.IcaoCode, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Airport with the same IcaoCode already exists.");
        }

        entity.Update(request.Name, request.IataCode, request.IcaoCode, request.CityId);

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
