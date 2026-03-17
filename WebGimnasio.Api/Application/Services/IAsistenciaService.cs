using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Application.Common;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.DTOs.Responses;

namespace WebGimnasio.Api.Application.Services;

public interface IAsistenciaService
{
    Task<OperationResult<AsistenciaResponse>> CreateAsync(CreateAsistenciaRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<AsistenciaResponse>> UpdateAsync(Guid id, UpdateAsistenciaRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<AsistenciaResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<IReadOnlyList<AsistenciaResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
