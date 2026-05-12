using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IContinent
{
    Task<IReadOnlyList<Continent>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Continent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Continent entity, CancellationToken cancellationToken = default);
    void Update(Continent entity);
    void Delete(Continent entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
