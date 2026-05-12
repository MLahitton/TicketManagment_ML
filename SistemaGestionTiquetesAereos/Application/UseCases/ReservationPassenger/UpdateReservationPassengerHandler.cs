using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationPassengerHandler : IRequestHandler<UpdateReservationPassengerCommand, bool>
{
    private readonly IReservationPassenger _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateReservationPassengerHandler(IReservationPassenger repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateReservationPassengerCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationPassenger", request.Id);
        }



        entity.Update(request.ReservationId, request.PassengerId);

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
