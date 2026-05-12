using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class CabinTypeRepository : ICabinType
{
    private readonly AppDbContext _context;

    public CabinTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CabinType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CabinType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CabinType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CabinType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(CabinType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<CabinType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(CabinType entity)
    {
        _context.Set<CabinType>().Update(entity);
    }

    public void Delete(CabinType entity)
    {
        _context.Set<CabinType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<CabinType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
