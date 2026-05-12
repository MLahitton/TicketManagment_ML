using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FlightStatusRepository : IFlightStatus
{
    private readonly AppDbContext _context;

    public FlightStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FlightStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightStatus>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<FlightStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightStatus>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(FlightStatus entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<FlightStatus>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(FlightStatus entity)
    {
        _context.Set<FlightStatus>().Update(entity);
    }

    public void Delete(FlightStatus entity)
    {
        _context.Set<FlightStatus>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<FlightStatus>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
