using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class SeatLocationTypeRepository : ISeatLocationType
{
    private readonly AppDbContext _context;

    public SeatLocationTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<SeatLocationType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<SeatLocationType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<SeatLocationType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<SeatLocationType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(SeatLocationType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<SeatLocationType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(SeatLocationType entity)
    {
        _context.Set<SeatLocationType>().Update(entity);
    }

    public void Delete(SeatLocationType entity)
    {
        _context.Set<SeatLocationType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<SeatLocationType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
