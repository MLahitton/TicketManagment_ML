using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetTicketByIdHandler : IRequestHandler<GetTicketByIdQuery, Ticket>
{
    private readonly ITicket _repository;

    public GetTicketByIdHandler(ITicket repository)
    {
        _repository = repository;
    }

    public async Task<Ticket> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Ticket", request.Id);
        }

        return entity;
    }
}
