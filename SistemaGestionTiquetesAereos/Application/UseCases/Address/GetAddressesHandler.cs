using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAddressesHandler : IRequestHandler<GetAddressesQuery, IReadOnlyList<Address>>
{
    private readonly IAddress _repository;

    public GetAddressesHandler(IAddress repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Address>> Handle(GetAddressesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
