using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IRouteStop
{
    Task<IReadOnlyList<RouteStop>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RouteStop?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(RouteStop entity, CancellationToken cancellationToken = default);
    void Update(RouteStop entity);
    void Delete(RouteStop entity);
}
