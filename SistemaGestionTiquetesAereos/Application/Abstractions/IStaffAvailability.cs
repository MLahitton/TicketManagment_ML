using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IStaffAvailability
{
    Task<IReadOnlyList<StaffAvailability>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<StaffAvailability?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(StaffAvailability entity, CancellationToken cancellationToken = default);
    void Update(StaffAvailability entity);
    void Delete(StaffAvailability entity);
}
