using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetStaffByIdHandler : IRequestHandler<GetStaffByIdQuery, Staff>
{
    private readonly IStaff _repository;

    public GetStaffByIdHandler(IStaff repository)
    {
        _repository = repository;
    }

    public async Task<Staff> Handle(GetStaffByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("Staff", request.Id);
        }

        return entity;
    }
}
