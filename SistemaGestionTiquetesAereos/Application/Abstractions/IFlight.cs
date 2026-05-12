using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFlight
{
    Task<IReadOnlyList<Flight>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Flight?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Flight entity, CancellationToken cancellationToken = default);
    void Update(Flight entity);
    void Delete(Flight entity);
    Task<bool> ExistsByFlightCodeAsync(string flightCode, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
