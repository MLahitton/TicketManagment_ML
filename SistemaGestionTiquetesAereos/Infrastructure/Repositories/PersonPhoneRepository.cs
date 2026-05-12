using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PersonPhoneRepository : IPersonPhone
{
    private readonly AppDbContext _context;

    public PersonPhoneRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PersonPhone>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PersonPhone>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PersonPhone?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PersonPhone>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PersonPhone entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PersonPhone>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PersonPhone entity)
    {
        _context.Set<PersonPhone>().Update(entity);
    }

    public void Delete(PersonPhone entity)
    {
        _context.Set<PersonPhone>().Remove(entity);
    }

    public async Task<bool> ExistsByNumberAsync(string number, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (number ?? string.Empty).Trim();
        return await _context.Set<PersonPhone>()
            .AsNoTracking()
            .AnyAsync(x => x.Number == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
