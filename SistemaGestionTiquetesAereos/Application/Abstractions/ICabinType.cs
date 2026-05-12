using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICabinType
{
    Task<IReadOnlyList<CabinType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CabinType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CabinType entity, CancellationToken cancellationToken = default);
    void Update(CabinType entity);
    void Delete(CabinType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
