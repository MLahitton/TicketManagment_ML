using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateStaffAvailabilityHandler : IRequestHandler<UpdateStaffAvailabilityCommand, bool>
{
    private readonly IStaffAvailability _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStaffAvailabilityHandler(IStaffAvailability repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateStaffAvailabilityCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("StaffAvailability", request.Id);
        }



        entity.Update(request.StaffId, request.AvailabilityStatusId, request.AvailableFrom, request.AvailableTo);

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
