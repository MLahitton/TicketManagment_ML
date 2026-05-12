using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ISeatLocationType
{
    Task<IReadOnlyList<SeatLocationType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SeatLocationType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(SeatLocationType entity, CancellationToken cancellationToken = default);
    void Update(SeatLocationType entity);
    void Delete(SeatLocationType entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
