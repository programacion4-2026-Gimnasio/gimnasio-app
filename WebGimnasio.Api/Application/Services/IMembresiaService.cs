using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Application.Common;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.DTOs.Responses;

namespace WebGimnasio.Api.Application.Services;

public interface IMembresiaService
{
    Task<OperationResult<MembresiaResponse>> CreateAsync(CreateMembresiaRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<MembresiaResponse>> UpdateAsync(Guid id, UpdateMembresiaRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<MembresiaResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<IReadOnlyList<MembresiaResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
