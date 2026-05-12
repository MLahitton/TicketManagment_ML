using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFlightStatusTransition
{
    Task<IReadOnlyList<FlightStatusTransition>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FlightStatusTransition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(FlightStatusTransition entity, CancellationToken cancellationToken = default);
    void Update(FlightStatusTransition entity);
    void Delete(FlightStatusTransition entity);
}
