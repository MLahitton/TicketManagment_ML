using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Domain.Exceptions;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetStaffPositionByIdHandler : IRequestHandler<GetStaffPositionByIdQuery, StaffPosition>
{
    private readonly IStaffPosition _repository;

    public GetStaffPositionByIdHandler(IStaffPosition repository)
    {
        _repository = repository;
    }

    public async Task<StaffPosition> Handle(GetStaffPositionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new EntityNotFoundException("StaffPosition", request.Id);
        }

        return entity;
    }
}
