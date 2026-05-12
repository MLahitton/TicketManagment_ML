using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetStaffHandler : IRequestHandler<GetStaffQuery, IReadOnlyList<Staff>>
{
    private readonly IStaff _repository;

    public GetStaffHandler(IStaff repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Staff>> Handle(GetStaffQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
