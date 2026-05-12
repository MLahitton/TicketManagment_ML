using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IStaff
{
    Task<IReadOnlyList<Staff>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Staff?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Staff entity, CancellationToken cancellationToken = default);
    void Update(Staff entity);
    void Delete(Staff entity);
}
