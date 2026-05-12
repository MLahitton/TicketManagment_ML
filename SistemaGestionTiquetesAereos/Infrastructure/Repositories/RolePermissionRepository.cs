using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class RolePermissionRepository : IRolePermission
{
    private readonly AppDbContext _context;

    public RolePermissionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<RolePermission>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<RolePermission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RolePermission>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(RolePermission entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<RolePermission>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(RolePermission entity)
    {
        _context.Set<RolePermission>().Update(entity);
    }

    public void Delete(RolePermission entity)
    {
        _context.Set<RolePermission>().Remove(entity);
    }
}
