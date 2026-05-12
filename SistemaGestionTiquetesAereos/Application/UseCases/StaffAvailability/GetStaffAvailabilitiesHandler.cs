using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetStaffAvailabilitiesHandler : IRequestHandler<GetStaffAvailabilitiesQuery, IReadOnlyList<StaffAvailability>>
{
    private readonly IStaffAvailability _repository;

    public GetStaffAvailabilitiesHandler(IStaffAvailability repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<StaffAvailability>> Handle(GetStaffAvailabilitiesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
