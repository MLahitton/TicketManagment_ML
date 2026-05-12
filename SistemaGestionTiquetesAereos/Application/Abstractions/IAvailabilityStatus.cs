using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAvailabilityStatus
{
    Task<IReadOnlyList<AvailabilityStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AvailabilityStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AvailabilityStatus entity, CancellationToken cancellationToken = default);
    void Update(AvailabilityStatus entity);
    void Delete(AvailabilityStatus entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
