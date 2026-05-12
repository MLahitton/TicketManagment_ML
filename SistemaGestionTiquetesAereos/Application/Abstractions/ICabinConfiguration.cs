using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface ICabinConfiguration
{
    Task<IReadOnlyList<CabinConfiguration>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CabinConfiguration?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(CabinConfiguration entity, CancellationToken cancellationToken = default);
    void Update(CabinConfiguration entity);
    void Delete(CabinConfiguration entity);
}
