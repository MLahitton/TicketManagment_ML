using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAircraftManufacturersHandler : IRequestHandler<GetAircraftManufacturersQuery, IReadOnlyList<AircraftManufacturer>>
{
    private readonly IAircraftManufacturer _repository;

    public GetAircraftManufacturersHandler(IAircraftManufacturer repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<AircraftManufacturer>> Handle(GetAircraftManufacturersQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
