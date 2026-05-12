using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPersonEmailByIdHandler : IRequestHandler<GetPersonEmailByIdQuery, PersonEmail>
{
    private readonly IPersonEmail _repository;

    public GetPersonEmailByIdHandler(IPersonEmail repository)
    {
        _repository = repository;
    }

    public async Task<PersonEmail> Handle(GetPersonEmailByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PersonEmail", request.Id);
        }

        return entity;
    }
}
