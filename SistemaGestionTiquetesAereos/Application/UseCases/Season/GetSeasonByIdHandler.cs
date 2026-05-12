using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetSeasonByIdHandler : IRequestHandler<GetSeasonByIdQuery, Season>
{
    private readonly ISeason _repository;

    public GetSeasonByIdHandler(ISeason repository)
    {
        _repository = repository;
    }

    public async Task<Season> Handle(GetSeasonByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Season", request.Id);
        }

        return entity;
    }
}
