using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetTicketStatusesHandler : IRequestHandler<GetTicketStatusesQuery, IReadOnlyList<TicketStatus>>
{
    private readonly ITicketStatus _repository;

    public GetTicketStatusesHandler(ITicketStatus repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<TicketStatus>> Handle(GetTicketStatusesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
