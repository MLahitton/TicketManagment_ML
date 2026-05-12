using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AirlineRepository : IAirline
{
    private readonly AppDbContext _context;

    public AirlineRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Airline>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Airline>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Airline?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Airline>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Airline entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Airline>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Airline entity)
    {
        _context.Set<Airline>().Update(entity);
    }

    public void Delete(Airline entity)
    {
        _context.Set<Airline>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<Airline>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }

    public async Task<bool> ExistsByIataCodeAsync(string iataCode, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (iataCode ?? string.Empty).Trim();
        return await _context.Set<Airline>()
            .AsNoTracking()
            .AnyAsync(x => x.IataCode == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
