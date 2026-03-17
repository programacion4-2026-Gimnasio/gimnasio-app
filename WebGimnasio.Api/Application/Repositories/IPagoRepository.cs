using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Domain.Entities;

namespace WebGimnasio.Api.Application.Repositories;

public interface IPagoRepository
{
    Task<IReadOnlyList<Pago>> GetAllAsync(bool includeDeleted = false, CancellationToken ct = default);
    Task<Pago?> GetByIdAsync(Guid id, bool includeDeleted = false, CancellationToken ct = default);
    Task AddAsync(Pago pago, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> HardDeleteAsync(Guid id, CancellationToken ct = default);
}
