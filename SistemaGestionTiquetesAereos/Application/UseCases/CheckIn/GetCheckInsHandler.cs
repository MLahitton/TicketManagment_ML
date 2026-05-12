using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetCheckInsHandler : IRequestHandler<GetCheckInsQuery, IReadOnlyList<CheckIn>>
{
    private readonly ICheckIn _repository;

    public GetCheckInsHandler(ICheckIn repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<CheckIn>> Handle(GetCheckInsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
