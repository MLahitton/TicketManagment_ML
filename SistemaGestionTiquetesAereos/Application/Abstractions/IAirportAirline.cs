using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAirportAirline
{
    Task<IReadOnlyList<AirportAirline>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AirportAirline?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(AirportAirline entity, CancellationToken cancellationToken = default);
    void Update(AirportAirline entity);
    void Delete(AirportAirline entity);
}
