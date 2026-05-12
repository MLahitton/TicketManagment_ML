using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FlightSeatRepository : IFlightSeat
{
    private readonly AppDbContext _context;

    public FlightSeatRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FlightSeat>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightSeat>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<FlightSeat?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightSeat>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(FlightSeat entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<FlightSeat>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(FlightSeat entity)
    {
        _context.Set<FlightSeat>().Update(entity);
    }

    public void Delete(FlightSeat entity)
    {
        _context.Set<FlightSeat>().Remove(entity);
    }
}
