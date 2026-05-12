using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAircraft
{
    Task<IReadOnlyList<Aircraft>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Aircraft?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Aircraft entity, CancellationToken cancellationToken = default);
    void Update(Aircraft entity);
    void Delete(Aircraft entity);
    Task<bool> ExistsByTailNumberAsync(string tailNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
