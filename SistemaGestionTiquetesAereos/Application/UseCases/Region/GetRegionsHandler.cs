using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRegionsHandler : IRequestHandler<GetRegionsQuery, IReadOnlyList<Region>>
{
    private readonly IRegion _repository;

    public GetRegionsHandler(IRegion repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Region>> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
