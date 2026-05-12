using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class FlightAssignmentRepository : IFlightAssignment
{
    private readonly AppDbContext _context;

    public FlightAssignmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FlightAssignment>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightAssignment>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<FlightAssignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<FlightAssignment>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(FlightAssignment entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<FlightAssignment>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(FlightAssignment entity)
    {
        _context.Set<FlightAssignment>().Update(entity);
    }

    public void Delete(FlightAssignment entity)
    {
        _context.Set<FlightAssignment>().Remove(entity);
    }
}
