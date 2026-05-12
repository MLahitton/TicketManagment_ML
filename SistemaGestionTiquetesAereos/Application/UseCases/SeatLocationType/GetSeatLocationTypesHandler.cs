using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetSeatLocationTypesHandler : IRequestHandler<GetSeatLocationTypesQuery, IReadOnlyList<SeatLocationType>>
{
    private readonly ISeatLocationType _repository;

    public GetSeatLocationTypesHandler(ISeatLocationType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<SeatLocationType>> Handle(GetSeatLocationTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
