using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetReservationStatusesHandler : IRequestHandler<GetReservationStatusesQuery, IReadOnlyList<ReservationStatus>>
{
    private readonly IReservationStatus _repository;

    public GetReservationStatusesHandler(IReservationStatus repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<ReservationStatus>> Handle(GetReservationStatusesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
