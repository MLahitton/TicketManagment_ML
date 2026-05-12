using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationStatusTransitionsHandler : IRequestHandler<GetReservationStatusTransitionsQuery, IReadOnlyList<ReservationStatusTransition>>
{
    private readonly IReservationStatusTransition _repository;

    public GetReservationStatusTransitionsHandler(IReservationStatusTransition repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<ReservationStatusTransition>> Handle(GetReservationStatusTransitionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
