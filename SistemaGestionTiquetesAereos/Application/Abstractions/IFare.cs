using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFare
{
    Task<IReadOnlyList<Fare>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Fare?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Fare entity, CancellationToken cancellationToken = default);
    void Update(Fare entity);
    void Delete(Fare entity);
}
