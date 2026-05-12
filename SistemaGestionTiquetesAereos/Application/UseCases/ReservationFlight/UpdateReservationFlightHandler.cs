using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateReservationFlightHandler : IRequestHandler<UpdateReservationFlightCommand, bool>
{
    private readonly IReservationFlight _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateReservationFlightHandler(IReservationFlight repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateReservationFlightCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationFlight", request.Id);
        }



        entity.Update(request.ReservationId, request.FlightId);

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
