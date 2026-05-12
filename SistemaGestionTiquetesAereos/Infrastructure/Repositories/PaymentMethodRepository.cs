using AirlineTicketSystem.Application.Abstractions;
using AirlineTicketSystem.Domain.Entities;
using AirlineTicketSystem.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AirlineTicketSystem.Infrastructure.Repositories;

public sealed class PaymentMethodRepository : IPaymentMethod
{
    private readonly AppDbContext _context;

    public PaymentMethodRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PaymentMethod>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<PaymentMethod>()
            .AsNoTracking()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<PaymentMethod?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<PaymentMethod>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task AddAsync(PaymentMethod entity, CancellationToken cancellationToken = default)
    {
        return _context.Set<PaymentMethod>().AddAsync(entity, cancellationToken).AsTask();
    }

    public void Update(PaymentMethod entity)
    {
        _context.Set<PaymentMethod>().Update(entity);
    }

    public void Delete(PaymentMethod entity)
    {
        _context.Set<PaymentMethod>().Remove(entity);
    }
}
