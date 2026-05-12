using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRoadTypesHandler : IRequestHandler<GetRoadTypesQuery, IReadOnlyList<RoadType>>
{
    private readonly IRoadType _repository;

    public GetRoadTypesHandler(IRoadType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<RoadType>> Handle(GetRoadTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
