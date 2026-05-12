using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCabinConfigurationsHandler : IRequestHandler<GetCabinConfigurationsQuery, IReadOnlyList<CabinConfiguration>>
{
    private readonly ICabinConfiguration _repository;

    public GetCabinConfigurationsHandler(ICabinConfiguration repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CabinConfiguration>> Handle(GetCabinConfigurationsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
