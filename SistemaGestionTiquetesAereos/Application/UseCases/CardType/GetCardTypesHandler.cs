using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCardTypesHandler : IRequestHandler<GetCardTypesQuery, IReadOnlyList<CardType>>
{
    private readonly ICardType _repository;

    public GetCardTypesHandler(ICardType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CardType>> Handle(GetCardTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
