using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightSeatHandler : IRequestHandler<UpdateFlightSeatCommand, bool>
{
    private readonly IFlightSeat _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFlightSeatHandler(IFlightSeat repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateFlightSeatCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("FlightSeat", request.Id);
        }



        entity.Update(request.FlightId, request.SeatNumber, request.SeatLocationTypeId, request.AvailabilityStatusId);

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
