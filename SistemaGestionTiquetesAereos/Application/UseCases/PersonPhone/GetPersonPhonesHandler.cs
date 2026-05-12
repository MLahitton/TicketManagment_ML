using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPersonPhonesHandler : IRequestHandler<GetPersonPhonesQuery, IReadOnlyList<PersonPhone>>
{
    private readonly IPersonPhone _repository;

    public GetPersonPhonesHandler(IPersonPhone repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PersonPhone>> Handle(GetPersonPhonesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
