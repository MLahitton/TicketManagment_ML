using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPersonByIdHandler : IRequestHandler<GetPersonByIdQuery, Person>
{
    private readonly IPerson _repository;

    public GetPersonByIdHandler(IPerson repository)
    {
        _repository = repository;
    }

    public async Task<Person> Handle(GetPersonByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Person", request.Id);
        }

        return entity;
    }
}
