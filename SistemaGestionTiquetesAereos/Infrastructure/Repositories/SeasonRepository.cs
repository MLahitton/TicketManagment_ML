using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class SeasonRepository : ISeason
{
    private readonly AppDbContext _context;

    public SeasonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Season>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Season>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Season?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Season>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Season entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Season>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Season entity)
    {
        _context.Set<Season>().Update(entity);
    }

    public void Delete(Season entity)
    {
        _context.Set<Season>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<Season>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
