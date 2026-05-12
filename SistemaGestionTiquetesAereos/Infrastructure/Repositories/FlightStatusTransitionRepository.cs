using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FlightStatusTransitionRepository : IFlightStatusTransition
{
    private readonly AppDbContext _context;

    public FlightStatusTransitionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FlightStatusTransition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightStatusTransition>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<FlightStatusTransition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightStatusTransition>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(FlightStatusTransition entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<FlightStatusTransition>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(FlightStatusTransition entity)
    {
        _context.Set<FlightStatusTransition>().Update(entity);
    }

    public void Delete(FlightStatusTransition entity)
    {
        _context.Set<FlightStatusTransition>().Remove(entity);
    }
}
