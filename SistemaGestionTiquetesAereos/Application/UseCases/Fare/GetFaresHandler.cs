using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetFaresHandler : IRequestHandler<GetFaresQuery, IReadOnlyList<Fare>>
{
    private readonly IFare _repository;

    public GetFaresHandler(IFare repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Fare>> Handle(GetFaresQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
