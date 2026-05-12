using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAvailabilityStatusByIdHandler : IRequestHandler<GetAvailabilityStatusByIdQuery, AvailabilityStatus>
{
    private readonly IAvailabilityStatus _repository;

    public GetAvailabilityStatusByIdHandler(IAvailabilityStatus repository)
    {
        _repository = repository;
    }

    public async Task<AvailabilityStatus> Handle(GetAvailabilityStatusByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("AvailabilityStatus", request.Id);
        }

        return entity;
    }
}
