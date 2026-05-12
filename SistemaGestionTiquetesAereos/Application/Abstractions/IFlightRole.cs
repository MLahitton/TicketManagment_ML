using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFlightRole
{
    Task<IReadOnlyList<FlightRole>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FlightRole?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(FlightRole entity, CancellationToken cancellationToken = default);
    void Update(FlightRole entity);
    void Delete(FlightRole entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
