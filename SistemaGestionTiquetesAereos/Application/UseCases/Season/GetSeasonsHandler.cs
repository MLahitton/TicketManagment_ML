using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetSeasonsHandler : IRequestHandler<GetSeasonsQuery, IReadOnlyList<Season>>
{
    private readonly ISeason _repository;

    public GetSeasonsHandler(ISeason repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Season>> Handle(GetSeasonsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
