using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IFlightSeat
{
    Task<IReadOnlyList<FlightSeat>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FlightSeat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(FlightSeat entity, CancellationToken cancellationToken = default);
    void Update(FlightSeat entity);
    void Delete(FlightSeat entity);
}
