using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCardIssuerByIdHandler : IRequestHandler<GetCardIssuerByIdQuery, CardIssuer>
{
    private readonly ICardIssuer _repository;

    public GetCardIssuerByIdHandler(ICardIssuer repository)
    {
        _repository = repository;
    }

    public async Task<CardIssuer> Handle(GetCardIssuerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CardIssuer", request.Id);
        }

        return entity;
    }
}
