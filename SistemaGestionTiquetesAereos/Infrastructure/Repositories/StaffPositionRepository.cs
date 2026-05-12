using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class StaffPositionRepository : IStaffPosition
{
    private readonly AppDbContext _context;

    public StaffPositionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StaffPosition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<StaffPosition>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<StaffPosition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<StaffPosition>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(StaffPosition entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<StaffPosition>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(StaffPosition entity)
    {
        _context.Set<StaffPosition>().Update(entity);
    }

    public void Delete(StaffPosition entity)
    {
        _context.Set<StaffPosition>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<StaffPosition>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
