using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class InvoiceItemTypeRepository : IInvoiceItemType
{
    private readonly AppDbContext _context;

    public InvoiceItemTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<InvoiceItemType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceItemType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<InvoiceItemType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<InvoiceItemType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(InvoiceItemType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<InvoiceItemType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(InvoiceItemType entity)
    {
        _context.Set<InvoiceItemType>().Update(entity);
    }

    public void Delete(InvoiceItemType entity)
    {
        _context.Set<InvoiceItemType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<InvoiceItemType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
