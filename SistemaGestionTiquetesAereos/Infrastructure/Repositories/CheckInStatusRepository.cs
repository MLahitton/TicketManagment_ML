using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class CheckInStatusRepository : ICheckInStatus
{
    private readonly AppDbContext _context;

    public CheckInStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CheckInStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CheckInStatus>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CheckInStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CheckInStatus>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(CheckInStatus entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<CheckInStatus>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(CheckInStatus entity)
    {
        _context.Set<CheckInStatus>().Update(entity);
    }

    public void Delete(CheckInStatus entity)
    {
        _context.Set<CheckInStatus>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<CheckInStatus>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
