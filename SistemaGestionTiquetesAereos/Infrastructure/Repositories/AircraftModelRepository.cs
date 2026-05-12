using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AircraftModelRepository : IAircraftModel
{
    private readonly AppDbContext _context;

    public AircraftModelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AircraftModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<AircraftModel>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<AircraftModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<AircraftModel>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(AircraftModel entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<AircraftModel>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(AircraftModel entity)
    {
        _context.Set<AircraftModel>().Update(entity);
    }

    public void Delete(AircraftModel entity)
    {
        _context.Set<AircraftModel>().Remove(entity);
    }
}
