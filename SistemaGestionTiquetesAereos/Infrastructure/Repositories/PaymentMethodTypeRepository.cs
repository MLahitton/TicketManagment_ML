using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PaymentMethodTypeRepository : IPaymentMethodType
{
    private readonly AppDbContext _context;

    public PaymentMethodTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PaymentMethodType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PaymentMethodType>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PaymentMethodType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PaymentMethodType>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PaymentMethodType entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PaymentMethodType>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PaymentMethodType entity)
    {
        _context.Set<PaymentMethodType>().Update(entity);
    }

    public void Delete(PaymentMethodType entity)
    {
        _context.Set<PaymentMethodType>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<PaymentMethodType>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
