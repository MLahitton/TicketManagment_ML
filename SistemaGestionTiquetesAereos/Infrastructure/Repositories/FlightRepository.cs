using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FlightRepository : IFlight
{
    private readonly AppDbContext _context;

    public FlightRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Flight>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Flight>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Flight?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Flight>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Flight entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Flight>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Flight entity)
    {
        _context.Set<Flight>().Update(entity);
    }

    public void Delete(Flight entity)
    {
        _context.Set<Flight>().Remove(entity);
    }

    public async Task<bool> ExistsByFlightCodeAsync(string flightCode, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (flightCode ?? string.Empty).Trim();
        return await _context.Set<Flight>()
            .AsNoTracking()
            .AnyAsync(x => x.FlightCode == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
