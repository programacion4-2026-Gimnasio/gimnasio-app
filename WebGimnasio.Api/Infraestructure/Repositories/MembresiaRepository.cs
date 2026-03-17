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

public class MembresiaRepository : IMembresiaRepository
{
    private readonly GimnasioDbContext _db;

    public MembresiaRepository(GimnasioDbContext db) => _db = db;

    public async Task<IReadOnlyList<Membresia>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Membresia> q = _db.Membresias.AsNoTracking();
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q
            .OrderByDescending(p => p.FechaInicio)
            .ToListAsync(ct);
    }

    public async Task<Membresia?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Membresia> q = _db.Membresias;
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddAsync(Membresia membresia, CancellationToken ct = default)
    {
        await _db.Membresias.AddAsync(membresia, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var membresia = await _db.Membresias.FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (membresia is null) return false;

        membresia.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var membresia = await _db.Membresias
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (membresia is null) return false;

        _db.Membresias.Remove(membresia);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
