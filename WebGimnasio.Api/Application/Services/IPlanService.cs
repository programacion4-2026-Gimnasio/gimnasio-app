using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebGimnasio.Api.Application.Common;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.DTOs.Responses;

namespace WebGimnasio.Api.Application.Services;

public interface IPlanService
{
    Task<OperationResult<PlanResponse>> CreateAsync(CreatePlanRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<PlanResponse>> UpdateAsync(Guid id, UpdatePlanRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<PlanResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OperationResult<IReadOnlyList<PlanResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
