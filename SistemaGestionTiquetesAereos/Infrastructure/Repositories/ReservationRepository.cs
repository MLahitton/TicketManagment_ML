using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class ReservationRepository : IReservation
{
    private readonly AppDbContext _context;

    public ReservationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Reservation>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Reservation>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Reservation>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Reservation entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Reservation>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Reservation entity)
    {
        _context.Set<Reservation>().Update(entity);
    }

    public void Delete(Reservation entity)
    {
        _context.Set<Reservation>().Remove(entity);
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (code ?? string.Empty).Trim();
        return await _context.Set<Reservation>()
            .AsNoTracking()
            .AnyAsync(x => x.Code == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
