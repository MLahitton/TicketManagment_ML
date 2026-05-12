using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetTicketsHandler : IRequestHandler<GetTicketsQuery, IReadOnlyList<Ticket>>
{
    private readonly ITicket _repository;

    public GetTicketsHandler(ITicket repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Ticket>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
