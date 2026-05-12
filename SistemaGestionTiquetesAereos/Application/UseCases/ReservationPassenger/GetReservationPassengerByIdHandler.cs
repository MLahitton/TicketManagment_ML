using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationPassengerByIdHandler : IRequestHandler<GetReservationPassengerByIdQuery, ReservationPassenger>
{
    private readonly IReservationPassenger _repository;

    public GetReservationPassengerByIdHandler(IReservationPassenger repository)
    {
        _repository = repository;
    }

    public async Task<ReservationPassenger> Handle(GetReservationPassengerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("ReservationPassenger", request.Id);
        }

        return entity;
    }
}
