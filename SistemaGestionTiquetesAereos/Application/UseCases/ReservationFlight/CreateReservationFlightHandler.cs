using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateReservationFlightHandler : IRequestHandler<CreateReservationFlightCommand, Guid>
{
    private readonly IReservationFlight _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReservationFlightHandler(IReservationFlight repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateReservationFlightCommand request, CancellationToken cancellationToken)
    {


        var entity = new ReservationFlight(request.ReservationId, request.FlightId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
