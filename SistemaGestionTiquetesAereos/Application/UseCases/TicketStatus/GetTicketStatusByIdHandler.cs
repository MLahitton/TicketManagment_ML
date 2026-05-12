using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetTicketStatusByIdHandler : IRequestHandler<GetTicketStatusByIdQuery, TicketStatus>
{
    private readonly ITicketStatus _repository;

    public GetTicketStatusByIdHandler(ITicketStatus repository)
    {
        _repository = repository;
    }

    public async Task<TicketStatus> Handle(GetTicketStatusByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("TicketStatus", request.Id);
        }

        return entity;
    }
}
