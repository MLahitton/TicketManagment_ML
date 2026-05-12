using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationPassengersHandler : IRequestHandler<GetReservationPassengersQuery, IReadOnlyList<ReservationPassenger>>
{
    private readonly IReservationPassenger _repository;

    public GetReservationPassengersHandler(IReservationPassenger repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<ReservationPassenger>> Handle(GetReservationPassengersQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
