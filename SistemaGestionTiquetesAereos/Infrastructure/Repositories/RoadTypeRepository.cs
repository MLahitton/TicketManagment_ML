using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class RoadTypeRepository : IRoadType
{
    private readonly AppDbContext _context;

    public RoadTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RoadType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<RoadType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<RoadType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<RoadType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(RoadType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<RoadType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(RoadType entity)
    {
        _context.Set<RoadType>().Update(entity);
    }

    public void Delete(RoadType entity)
    {
        _context.Set<RoadType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<RoadType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
