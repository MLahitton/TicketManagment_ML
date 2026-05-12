using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetContinentsHandler : IRequestHandler<GetContinentsQuery, IReadOnlyList<Continent>>
{
    private readonly IContinent _repository;

    public GetContinentsHandler(IContinent repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Continent>> Handle(GetContinentsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
