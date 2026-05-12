using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCardTypeByIdHandler : IRequestHandler<GetCardTypeByIdQuery, CardType>
{
    private readonly ICardType _repository;

    public GetCardTypeByIdHandler(ICardType repository)
    {
        _repository = repository;
    }

    public async Task<CardType> Handle(GetCardTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CardType", request.Id);
        }

        return entity;
    }
}
