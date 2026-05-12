using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetStaffAvailabilityByIdHandler : IRequestHandler<GetStaffAvailabilityByIdQuery, StaffAvailability>
{
    private readonly IStaffAvailability _repository;

    public GetStaffAvailabilityByIdHandler(IStaffAvailability repository)
    {
        _repository = repository;
    }

    public async Task<StaffAvailability> Handle(GetStaffAvailabilityByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("StaffAvailability", request.Id);
        }

        return entity;
    }
}
