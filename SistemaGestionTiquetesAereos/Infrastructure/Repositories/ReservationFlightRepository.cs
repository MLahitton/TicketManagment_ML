using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class ReservationFlightRepository : IReservationFlight
{
    private readonly AppDbContext _context;

    public ReservationFlightRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ReservationFlight>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationFlight>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReservationFlight?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ReservationFlight>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(ReservationFlight entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<ReservationFlight>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(ReservationFlight entity)
    {
        _context.Set<ReservationFlight>().Update(entity);
    }

    public void Delete(ReservationFlight entity)
    {
        _context.Set<ReservationFlight>().Remove(entity);
    }
}
