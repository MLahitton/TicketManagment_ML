using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPersonEmailsHandler : IRequestHandler<GetPersonEmailsQuery, IReadOnlyList<PersonEmail>>
{
    private readonly IPersonEmail _repository;

    public GetPersonEmailsHandler(IPersonEmail repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<PersonEmail>> Handle(GetPersonEmailsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
