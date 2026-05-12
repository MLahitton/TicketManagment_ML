using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPassengerTypeByIdHandler : IRequestHandler<GetPassengerTypeByIdQuery, PassengerType>
{
    private readonly IPassengerType _repository;

    public GetPassengerTypeByIdHandler(IPassengerType repository)
    {
        _repository = repository;
    }

    public async Task<PassengerType> Handle(GetPassengerTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("PassengerType", request.Id);
        }

        return entity;
    }
}
