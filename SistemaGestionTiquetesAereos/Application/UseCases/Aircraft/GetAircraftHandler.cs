using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAircraftHandler : IRequestHandler<GetAircraftQuery, IReadOnlyList<Aircraft>>
{
    private readonly IAircraft _repository;

    public GetAircraftHandler(IAircraft repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Aircraft>> Handle(GetAircraftQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
