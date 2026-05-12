using AirlineTicketSystem.Domain.Entities;

namespace AirlineTicketSystem.Application.Abstractions;

public interface IRolePermission
{
    Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RolePermission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(RolePermission entity, CancellationToken cancellationToken = default);
    void Update(RolePermission entity);
    void Delete(RolePermission entity);
}
