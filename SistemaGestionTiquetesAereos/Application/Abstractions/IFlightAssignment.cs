using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFlightAssignment
{
    Task<IReadOnlyList<FlightAssignment>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FlightAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(FlightAssignment entity, CancellationToken cancellationToken = default);
    void Update(FlightAssignment entity);
    void Delete(FlightAssignment entity);
}
