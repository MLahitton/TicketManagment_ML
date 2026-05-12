using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetSessionsHandler : IRequestHandler<GetSessionsQuery, IReadOnlyList<Session>>
{
    private readonly ISession _repository;

    public GetSessionsHandler(ISession repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Session>> Handle(GetSessionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
