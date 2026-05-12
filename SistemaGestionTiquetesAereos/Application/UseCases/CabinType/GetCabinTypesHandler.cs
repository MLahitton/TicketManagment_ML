using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCabinTypesHandler : IRequestHandler<GetCabinTypesQuery, IReadOnlyList<CabinType>>
{
    private readonly ICabinType _repository;

    public GetCabinTypesHandler(ICabinType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CabinType>> Handle(GetCabinTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
