using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetClientsHandler : IRequestHandler<GetClientsQuery, IReadOnlyList<Client>>
{
    private readonly IClient _repository;

    public GetClientsHandler(IClient repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Client>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
