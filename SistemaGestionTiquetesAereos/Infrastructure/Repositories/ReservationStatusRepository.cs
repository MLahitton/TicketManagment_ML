using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class ReservationStatusRepository : IReservationStatus
{
    private readonly AppDbContext _context;

    public ReservationStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ReservationStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationStatus>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReservationStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationStatus>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(ReservationStatus entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<ReservationStatus>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(ReservationStatus entity)
    {
        _context.Set<ReservationStatus>().Update(entity);
    }

    public void Delete(ReservationStatus entity)
    {
        _context.Set<ReservationStatus>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<ReservationStatus>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
