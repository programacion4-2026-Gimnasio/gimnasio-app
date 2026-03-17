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

public class AsistenciaRepository : IAsistenciaRepository
{
    private readonly GimnasioDbContext _db;

    public AsistenciaRepository(GimnasioDbContext db) => _db = db;

    public async Task<IReadOnlyList<Asistencia>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Asistencia> q = _db.Asistencias.AsNoTracking();
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q
            .OrderByDescending(p => p.FechaHoraEntrada)
            .ToListAsync(ct);
    }

    public async Task<Asistencia?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Asistencia> q = _db.Asistencias;
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddAsync(Asistencia asistencia, CancellationToken ct = default)
    {
        await _db.Asistencias.AddAsync(asistencia, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var asistencia = await _db.Asistencias.FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (asistencia is null) return false;

        asistencia.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var asistencia = await _db.Asistencias
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (asistencia is null) return false;

        _db.Asistencias.Remove(asistencia);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
