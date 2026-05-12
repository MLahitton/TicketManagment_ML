using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAirport
{
    Task<IReadOnlyList<Airport>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Airport?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Airport entity, CancellationToken cancellationToken = default);
    void Update(Airport entity);
    void Delete(Airport entity);
    Task<bool> ExistsByIataCodeAsync(string iataCode, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIcaoCodeAsync(string icaoCode, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
