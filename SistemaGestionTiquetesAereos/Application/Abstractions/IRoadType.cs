using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IRoadType
{
    Task<IReadOnlyList<RoadType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RoadType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(RoadType entity, CancellationToken cancellationToken = default);
    void Update(RoadType entity);
    void Delete(RoadType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
