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

public class PlanRepository : IPlanRepository
{
    private readonly GimnasioDbContext _db;

    public PlanRepository(GimnasioDbContext db) => _db = db;

    public async Task<IReadOnlyList<Plan>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Plan> q = _db.Planes.AsNoTracking();
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q
            .OrderBy(p => p.Nombre)
            .ToListAsync(ct);
    }

    public async Task<Plan?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Plan> q = _db.Planes;
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddAsync(Plan plan, CancellationToken ct = default)
    {
        await _db.Planes.AddAsync(plan, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _db.Planes.FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (plan is null) return false;

        plan.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _db.Planes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (plan is null) return false;

        _db.Planes.Remove(plan);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
