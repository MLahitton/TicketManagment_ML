using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationsHandler : IRequestHandler<GetReservationsQuery, IReadOnlyList<Reservation>>
{
    private readonly IReservation _repository;

    public GetReservationsHandler(IReservation repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Reservation>> Handle(GetReservationsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
