using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed class GetUsersHandler : IRequestHandler<GetUsersQuery, IReadOnlyList<User>>
{
    private readonly IUser _repository;

    public GetUsersHandler(IUser repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<User>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }
}
