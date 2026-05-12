using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetSessionByIdHandler : IRequestHandler<GetSessionByIdQuery, Session>
{
    private readonly ISession _repository;

    public GetSessionByIdHandler(ISession repository)
    {
        _repository = repository;
    }

    public async Task<Session> Handle(GetSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Session", request.Id);
        }

        return entity;
    }
}
