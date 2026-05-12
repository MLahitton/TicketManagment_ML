using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class AddressRepository : IAddress
{
    private readonly AppDbContext _context;

    public AddressRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Address>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<Address>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<Address>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(Address entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<Address>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(Address entity)
    {
        _context.Set<Address>().Update(entity);
    }

    public void Delete(Address entity)
    {
        _context.Set<Address>().Remove(entity);
    }
}
