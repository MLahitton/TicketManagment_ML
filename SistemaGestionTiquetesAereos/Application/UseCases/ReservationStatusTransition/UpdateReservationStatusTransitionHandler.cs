using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationStatusTransitionHandler : IRequestHandler<UpdateReservationStatusTransitionCommand, bool>
{
    private readonly IReservationStatusTransition _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateReservationStatusTransitionHandler(IReservationStatusTransition repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateReservationStatusTransitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationStatusTransition", request.Id);
        }



        entity.Update(request.ReservationId, request.FromStatusId, request.ToStatusId, request.ChangedAt);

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
