using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetStaffPositionsHandler : IRequestHandler<GetStaffPositionsQuery, IReadOnlyList<StaffPosition>>
{
    private readonly IStaffPosition _repository;

    public GetStaffPositionsHandler(IStaffPosition repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<StaffPosition>> Handle(GetStaffPositionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
