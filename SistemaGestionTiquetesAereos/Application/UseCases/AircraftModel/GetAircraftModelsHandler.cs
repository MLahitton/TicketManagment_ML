using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAircraftModelsHandler : IRequestHandler<GetAircraftModelsQuery, IReadOnlyList<AircraftModel>>
{
    private readonly IAircraftModel _repository;

    public GetAircraftModelsHandler(IAircraftModel repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<AircraftModel>> Handle(GetAircraftModelsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
