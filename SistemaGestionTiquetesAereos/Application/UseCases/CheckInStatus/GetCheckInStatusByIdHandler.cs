using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCheckInStatusByIdHandler : IRequestHandler<GetCheckInStatusByIdQuery, CheckInStatus>
{
    private readonly ICheckInStatus _repository;

    public GetCheckInStatusByIdHandler(ICheckInStatus repository)
    {
        _repository = repository;
    }

    public async Task<CheckInStatus> Handle(GetCheckInStatusByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("CheckInStatus", request.Id);
        }

        return entity;
    }
}
