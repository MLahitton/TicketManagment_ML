using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IAddress
{
    Task<IReadOnlyList<Address>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Address entity, CancellationToken cancellationToken = default);
    void Update(Address entity);
    void Delete(Address entity);
}
