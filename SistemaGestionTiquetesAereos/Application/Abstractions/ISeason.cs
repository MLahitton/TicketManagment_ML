using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ISeason
{
    Task<IReadOnlyList<Season>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Season?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Season entity, CancellationToken cancellationToken = default);
    void Update(Season entity);
    void Delete(Season entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
