using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICheckInStatus
{
    Task<IReadOnlyList<CheckInStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CheckInStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CheckInStatus entity, CancellationToken cancellationToken = default);
    void Update(CheckInStatus entity);
    void Delete(CheckInStatus entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
