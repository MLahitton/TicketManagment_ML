using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICheckIn
{
    Task<IReadOnlyList<CheckIn>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CheckIn?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CheckIn entity, CancellationToken cancellationToken = default);
    void Update(CheckIn entity);
    void Delete(CheckIn entity);
}
