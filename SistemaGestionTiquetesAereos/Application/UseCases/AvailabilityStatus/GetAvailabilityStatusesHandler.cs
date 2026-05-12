using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetAvailabilityStatusesHandler : IRequestHandler<GetAvailabilityStatusesQuery, IReadOnlyList<AvailabilityStatus>>
{
    private readonly IAvailabilityStatus _repository;

    public GetAvailabilityStatusesHandler(IAvailabilityStatus repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<AvailabilityStatus>> Handle(GetAvailabilityStatusesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
