using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetRolesHandler : IRequestHandler<GetRolesQuery, IReadOnlyList<Role>>
{
    private readonly IRole _repository;

    public GetRolesHandler(IRole repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Role>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
