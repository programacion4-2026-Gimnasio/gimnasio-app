using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Domain.Entities;

namespace WebGimnasio.Api.Application.Repositories;

public interface IMembresiaRepository
{
    Task<IReadOnlyList<Membresia>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default);
    Task<Membresia?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default);
    Task AddAsync(Membresia membresia, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
}
