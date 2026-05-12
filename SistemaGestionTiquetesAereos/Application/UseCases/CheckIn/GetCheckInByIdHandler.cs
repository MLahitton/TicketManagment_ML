using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCheckInByIdHandler : IRequestHandler<GetCheckInByIdQuery, CheckIn>
{
    private readonly ICheckIn _repository;

    public GetCheckInByIdHandler(ICheckIn repository)
    {
        _repository = repository;
    }

    public async Task<CheckIn> Handle(GetCheckInByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CheckIn", request.Id);
        }

        return entity;
    }
}
