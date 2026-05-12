using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AircraftManufacturerRepository : IAircraftManufacturer
{
    private readonly AppDbContext _context;

    public AircraftManufacturerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AircraftManufacturer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<AircraftManufacturer>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<AircraftManufacturer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AircraftManufacturer>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(AircraftManufacturer entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<AircraftManufacturer>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(AircraftManufacturer entity)
    {
        _context.Set<AircraftManufacturer>().Update(entity);
    }

    public void Delete(AircraftManufacturer entity)
    {
        _context.Set<AircraftManufacturer>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<AircraftManufacturer>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
