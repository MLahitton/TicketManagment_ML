using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PaymentStatusRepository : IPaymentStatus
{
    private readonly AppDbContext _context;

    public PaymentStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PaymentStatus>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PaymentStatus>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PaymentStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PaymentStatus>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PaymentStatus entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PaymentStatus>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PaymentStatus entity)
    {
        _context.Set<PaymentStatus>().Update(entity);
    }

    public void Delete(PaymentStatus entity)
    {
        _context.Set<PaymentStatus>().Remove(entity);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = (name ?? string.Empty).Trim();
        return await _context.Set<PaymentStatus>()
            .AsNoTracking()
            .AnyAsync(x => x.Name == normalized && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }
}
