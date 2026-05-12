using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFlightStatus
{
    Task<IReadOnlyList<FlightStatus>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FlightStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(FlightStatus entity, CancellationToken cancellationToken = default);
    void Update(FlightStatus entity);
    void Delete(FlightStatus entity);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
