using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAirline
{
    Task<IReadOnlyList<Airline>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Airline?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Airline entity, CancellationToken cancellationToken = default);
    void Update(Airline entity);
    void Delete(Airline entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIataCodeAsync(string iataCode, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
