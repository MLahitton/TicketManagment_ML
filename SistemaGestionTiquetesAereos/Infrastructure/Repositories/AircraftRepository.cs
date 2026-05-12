using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AircraftRepository : IAircraft
{
    private readonly AppDbContext _context;

    public AircraftRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Aircraft>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Aircraft>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Aircraft?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Aircraft>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Aircraft entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Aircraft>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Aircraft entity)
    {
        _context.Set<Aircraft>().Update(entity);
    }

    public void Delete(Aircraft entity)
    {
        _context.Set<Aircraft>().Remove(entity);
    }

    public async Task<bool> ExistsByTailNumberAsync(string tailNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (tailNumber ?? string.Empty).Trim();
        return await _context.Set<Aircraft>()
            .AsNoTracking()
            .AnyAsync(x => x.TailNumber == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
