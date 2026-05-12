using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRoutesHandler : IRequestHandler<GetRoutesQuery, IReadOnlyList<Route>>
{
    private readonly IRoute _repository;

    public GetRoutesHandler(IRoute repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Route>> Handle(GetRoutesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
