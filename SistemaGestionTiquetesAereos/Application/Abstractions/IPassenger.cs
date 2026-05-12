using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IPassenger
{
    Task<IReadOnlyList<Passenger>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Passenger?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Passenger entity, CancellationToken cancellationToken = default);
    void Update(Passenger entity);
    void Delete(Passenger entity);
}
