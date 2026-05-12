using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCardIssuersHandler : IRequestHandler<GetCardIssuersQuery, IReadOnlyList<CardIssuer>>
{
    private readonly ICardIssuer _repository;

    public GetCardIssuersHandler(ICardIssuer repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CardIssuer>> Handle(GetCardIssuersQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
