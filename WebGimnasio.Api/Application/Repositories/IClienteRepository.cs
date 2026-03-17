using WebGimnasio.Api.Domain.Entities;

namespace WebGimnasio.Api.Application.Repositories;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default);
    
    Task<Cliente?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default);
    
    Task AddAsync(Cliente cliente, CancellationToken ct = default);
    
    Task SaveChangesAsync(CancellationToken ct = default);
    
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);
    
    Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
}
