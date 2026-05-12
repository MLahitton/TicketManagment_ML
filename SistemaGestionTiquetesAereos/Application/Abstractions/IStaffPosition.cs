using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IStaffPosition
{
    Task<IReadOnlyList<StaffPosition>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<StaffPosition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(StaffPosition entity, CancellationToken cancellationToken = default);
    void Update(StaffPosition entity);
    void Delete(StaffPosition entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
