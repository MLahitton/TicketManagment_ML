using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPassengersHandler : IRequestHandler<GetPassengersQuery, IReadOnlyList<Passenger>>
{
    private readonly IPassenger _repository;

    public GetPassengersHandler(IPassenger repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Passenger>> Handle(GetPassengersQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
