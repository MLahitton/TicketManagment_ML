using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPeopleHandler : IRequestHandler<GetPeopleQuery, IReadOnlyList<Person>>
{
    private readonly IPerson _repository;

    public GetPeopleHandler(IPerson repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Person>> Handle(GetPeopleQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
