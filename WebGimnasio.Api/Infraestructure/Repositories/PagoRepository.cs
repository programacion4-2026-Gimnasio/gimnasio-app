using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebGimnasio.Api.Application.Repositories;
using WebGimnasio.Api.Domain.Entities;
using WebGimnasio.Api.Infraestructure.Persistence;

namespace WebGimnasio.Api.Infraestructure.Repositories;

public class PagoRepository : IPagoRepository
{
    private readonly GimnasioDbContext _db;

    public PagoRepository(GimnasioDbContext db) => _db = db;

    public async Task<IReadOnlyList<Pago>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Pago> q = _db.Pagos.AsNoTracking();
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q
            .OrderByDescending(p => p.FechaPago)
            .ToListAsync(ct);
    }

    public async Task<Pago?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Pago> q = _db.Pagos;
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddAsync(Pago pago, CancellationToken ct = default)
    {
        await _db.Pagos.AddAsync(pago, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var pago = await _db.Pagos.FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (pago is null) return false;

        pago.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var pago = await _db.Pagos
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (pago is null) return false;

        _db.Pagos.Remove(pago);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
