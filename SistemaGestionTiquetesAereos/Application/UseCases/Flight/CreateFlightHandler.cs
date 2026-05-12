using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightHandler : IRequestHandler<CreateFlightCommand, Guid>
{
    private readonly IFlight _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFlightHandler(IFlight repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsByFlightCodeAsync(request.FlightCode, null, cancellationToken))
        {
            throw new DuplicateEntityException("Flight with the same FlightCode already exists.");
        }

        var entity = new Flight(request.FlightCode, request.AirlineId, request.RouteId, request.AircraftId, request.DepartureDate, request.EstimatedArrivalDate, request.TotalCapacity, request.AvailableSeats, request.FlightStatusId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
