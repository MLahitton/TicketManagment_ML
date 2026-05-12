using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IReservationFlight
{
    Task<IReadOnlyList<ReservationFlight>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ReservationFlight?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReservationFlight entity, CancellationToken cancellationToken = default);
    void Update(ReservationFlight entity);
    void Delete(ReservationFlight entity);
}
