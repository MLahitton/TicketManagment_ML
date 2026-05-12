using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IRoute
{
    Task<IReadOnlyList<Route>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Route?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Route entity, CancellationToken cancellationToken = default);
    void Update(Route entity);
    void Delete(Route entity);
}
