using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class ReservationPassengerRepository : IReservationPassenger
{
    private readonly AppDbContext _context;

    public ReservationPassengerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ReservationPassenger>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationPassenger>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReservationPassenger?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationPassenger>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(ReservationPassenger entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<ReservationPassenger>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(ReservationPassenger entity)
    {
        _context.Set<ReservationPassenger>().Update(entity);
    }

    public void Delete(ReservationPassenger entity)
    {
        _context.Set<ReservationPassenger>().Remove(entity);
    }
}
