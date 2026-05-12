using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FlightRoleRepository : IFlightRole
{
    private readonly AppDbContext _context;

    public FlightRoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FlightRole>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightRole>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<FlightRole?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightRole>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(FlightRole entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<FlightRole>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(FlightRole entity)
    {
        _context.Set<FlightRole>().Update(entity);
    }

    public void Delete(FlightRole entity)
    {
        _context.Set<FlightRole>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<FlightRole>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
