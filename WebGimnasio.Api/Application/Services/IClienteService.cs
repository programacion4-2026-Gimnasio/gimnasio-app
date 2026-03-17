using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Application.Common;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.DTOs.Responses;

namespace WebGimnasio.Api.Application.Services;

public interface IClienteService
{
    Task<OperationResult<ClienteResponse>> CreateAsync(CreateClienteRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<ClienteResponse>> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<ClienteResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<IReadOnlyList<ClienteResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
