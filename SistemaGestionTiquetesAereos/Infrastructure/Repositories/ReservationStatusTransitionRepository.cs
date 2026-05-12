using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class ReservationStatusTransitionRepository : IReservationStatusTransition
{
    private readonly AppDbContext _context;

    public ReservationStatusTransitionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ReservationStatusTransition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationStatusTransition>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReservationStatusTransition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationStatusTransition>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(ReservationStatusTransition entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<ReservationStatusTransition>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(ReservationStatusTransition entity)
    {
        _context.Set<ReservationStatusTransition>().Update(entity);
    }

    public void Delete(ReservationStatusTransition entity)
    {
        _context.Set<ReservationStatusTransition>().Remove(entity);
    }
}
