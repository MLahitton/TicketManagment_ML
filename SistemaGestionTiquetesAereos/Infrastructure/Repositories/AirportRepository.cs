using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AirportRepository : IAirport
{
    private readonly AppDbContext _context;

    public AirportRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Airport>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Airport>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Airport?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Airport>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Airport entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Airport>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Airport entity)
    {
        _context.Set<Airport>().Update(entity);
    }

    public void Delete(Airport entity)
    {
        _context.Set<Airport>().Remove(entity);
    }

    public async Task<bool> ExistsByIataCodeAsync(string iataCode, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (iataCode ?? string.Empty).Trim();
        return await _context.Set<Airport>()
            .AsNoTracking()
            .AnyAsync(x => x.IataCode == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }

    public async Task<bool> ExistsByIcaoCodeAsync(string icaoCode, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (icaoCode ?? string.Empty).Trim();
        return await _context.Set<Airport>()
            .AsNoTracking()
            .AnyAsync(x => x.IcaoCode == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
