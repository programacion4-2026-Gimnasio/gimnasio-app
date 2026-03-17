using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Application.Common;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.DTOs.Responses;

namespace WebGimnasio.Api.Application.Services;

public interface IPagoService
{
    Task<OperationResult<PagoResponse>> CreateAsync(CreatePagoRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<PagoResponse>> UpdateAsync(Guid id, UpdatePagoRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<PagoResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<IReadOnlyList<PagoResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
