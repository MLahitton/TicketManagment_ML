using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPersonPhoneByIdHandler : IRequestHandler<GetPersonPhoneByIdQuery, PersonPhone>
{
    private readonly IPersonPhone _repository;

    public GetPersonPhoneByIdHandler(IPersonPhone repository)
    {
        _repository = repository;
    }

    public async Task<PersonPhone> Handle(GetPersonPhoneByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PersonPhone", request.Id);
        }

        return entity;
    }
}
