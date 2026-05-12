using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AvailabilityStatusRepository : IAvailabilityStatus
{
    private readonly AppDbContext _context;

    public AvailabilityStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AvailabilityStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<AvailabilityStatus>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<AvailabilityStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AvailabilityStatus>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(AvailabilityStatus entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<AvailabilityStatus>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(AvailabilityStatus entity)
    {
        _context.Set<AvailabilityStatus>().Update(entity);
    }

    public void Delete(AvailabilityStatus entity)
    {
        _context.Set<AvailabilityStatus>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<AvailabilityStatus>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
