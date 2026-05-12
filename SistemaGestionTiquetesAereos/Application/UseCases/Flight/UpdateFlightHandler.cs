using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class UpdateFlightHandler : IRequestHandler<UpdateFlightCommand, bool>
{
    private readonly IFlight _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFlightHandler(IFlight repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateFlightCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Flight", request.Id);
        }

        if (await _repository.ExistsByFlightCodeAsync(request.FlightCode, request.Id, cancellationToken))
        {
            throw new DuplicateEntityException("Flight with the same FlightCode already exists.");
        }

        entity.Update(request.FlightCode, request.AirlineId, request.RouteId, request.AircraftId, request.DepartureDate, request.EstimatedArrivalDate, request.TotalCapacity, request.AvailableSeats, request.FlightStatusId);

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
