using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PhoneCodeRepository : IPhoneCode
{
    private readonly AppDbContext _context;

    public PhoneCodeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PhoneCode>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PhoneCode>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PhoneCode?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PhoneCode>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PhoneCode entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PhoneCode>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PhoneCode entity)
    {
        _context.Set<PhoneCode>().Update(entity);
    }

    public void Delete(PhoneCode entity)
    {
        _context.Set<PhoneCode>().Remove(entity);
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (code ?? string.Empty).Trim();
        return await _context.Set<PhoneCode>()
            .AsNoTracking()
            .AnyAsync(x => x.Code == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
