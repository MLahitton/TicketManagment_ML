using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAirportAirlinesHandler : IRequestHandler<GetAirportAirlinesQuery, IReadOnlyList<AirportAirline>>
{
    private readonly IAirportAirline _repository;

    public GetAirportAirlinesHandler(IAirportAirline repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<AirportAirline>> Handle(GetAirportAirlinesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
