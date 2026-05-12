using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PersonRepository : IPerson
{
    private readonly AppDbContext _context;

    public PersonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Person>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Person>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Person?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Person>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Person entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Person>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Person entity)
    {
        _context.Set<Person>().Update(entity);
    }

    public void Delete(Person entity)
    {
        _context.Set<Person>().Remove(entity);
    }

    public async Task<bool> ExistsByDocumentNumberAsync(string documentNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (documentNumber ?? string.Empty).Trim();
        return await _context.Set<Person>()
            .AsNoTracking()
            .AnyAsync(x => x.DocumentNumber == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
