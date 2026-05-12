using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IReservationPassenger
{
    Task<IReadOnlyList<ReservationPassenger>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ReservationPassenger?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(ReservationPassenger entity, CancellationToken cancellationToken = default);
    void Update(ReservationPassenger entity);
    void Delete(ReservationPassenger entity);
}
