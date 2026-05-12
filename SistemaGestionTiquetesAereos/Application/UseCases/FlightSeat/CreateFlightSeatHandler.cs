using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class CreateFlightSeatHandler : IRequestHandler<CreateFlightSeatCommand, Guid>
{
    private readonly IFlightSeat _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateFlightSeatHandler(IFlightSeat repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateFlightSeatCommand request, CancellationToken cancellationToken)
    {


        var entity = new FlightSeat(request.FlightId, request.SeatNumber, request.SeatLocationTypeId, request.AvailabilityStatusId);

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
