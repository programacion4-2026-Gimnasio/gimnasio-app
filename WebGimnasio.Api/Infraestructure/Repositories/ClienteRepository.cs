using Microsoft.EntityFrameworkCore;
using WebGimnasio.Api.Application.Repositories;
using WebGimnasio.Api.Domain.Entities;
using WebGimnasio.Api.Infraestructure.Persistence;

namespace WebGimnasio.Api.Infraestructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly GimnasioDbContext _db;

    public ClienteRepository(GimnasioDbContext db) => _db = db;

    public async Task<IReadOnlyList<Cliente>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Cliente> q = _db.Clientes.AsNoTracking();
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q
            .OrderBy(p => p.Nombre)
            .ToListAsync(ct);
    }

    public async Task<Cliente?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default)
    {
        IQueryable<Cliente> q = _db.Clientes;
        
        if (includeDeleted)
            q = q.IgnoreQueryFilters();

        return await q.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddAsync(Cliente cliente, CancellationToken ct = default)
    {
        cliente.CreatedAtUtc = DateTime.UtcNow;
        await _db.Clientes.AddAsync(cliente, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await _db.Clientes.FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (cliente is null) return false;

        cliente.IsDeleted = true;
        cliente.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var cliente = await _db.Clientes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (cliente is null) return false;

        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
