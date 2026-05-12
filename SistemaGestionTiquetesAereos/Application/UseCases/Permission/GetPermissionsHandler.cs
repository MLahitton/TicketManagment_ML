using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetPermissionsHandler : IRequestHandler<GetPermissionsQuery, IReadOnlyList<Permission>>
{
    private readonly IPermission _repository;

    public GetPermissionsHandler(IPermission repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Permission>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
