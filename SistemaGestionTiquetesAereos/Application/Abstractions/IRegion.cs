using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IRegion
{
    Task<IReadOnlyList<Region>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Region?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Region entity, CancellationToken cancellationToken = default);
    void Update(Region entity);
    void Delete(Region entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
