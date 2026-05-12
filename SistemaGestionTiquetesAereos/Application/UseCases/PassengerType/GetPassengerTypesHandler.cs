using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPassengerTypesHandler : IRequestHandler<GetPassengerTypesQuery, IReadOnlyList<PassengerType>>
{
    private readonly IPassengerType _repository;

    public GetPassengerTypesHandler(IPassengerType repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PassengerType>> Handle(GetPassengerTypesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
