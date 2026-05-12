using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAirlinesHandler : IRequestHandler<GetAirlinesQuery, IReadOnlyList<Airline>>
{
    private readonly IAirline _repository;

    public GetAirlinesHandler(IAirline repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Airline>> Handle(GetAirlinesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
