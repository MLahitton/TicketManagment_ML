using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCheckInStatusesHandler : IRequestHandler<GetCheckInStatusesQuery, IReadOnlyList<CheckInStatus>>
{
    private readonly ICheckInStatus _repository;

    public GetCheckInStatusesHandler(ICheckInStatus repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CheckInStatus>> Handle(GetCheckInStatusesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
