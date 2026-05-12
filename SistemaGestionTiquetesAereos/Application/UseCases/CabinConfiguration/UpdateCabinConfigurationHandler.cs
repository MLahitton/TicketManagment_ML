using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateCabinConfigurationHandler : IRequestHandler<UpdateCabinConfigurationCommand, bool>
{
    private readonly ICabinConfiguration _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCabinConfigurationHandler(ICabinConfiguration repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateCabinConfigurationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CabinConfiguration", request.Id);
        }



        entity.Update(request.AircraftId, request.CabinTypeId, request.SeatCount);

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
