using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WebGimnasio.Api.Application.Common;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.DTOs.Responses;
using WebGimnasio.Api.Application.Repositories;
using WebGimnasio.Api.Domain.Entities;

namespace WebGimnasio.Api.Application.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly ILogger<PlanService> _logger;

    public PlanService(IPlanRepository planRepository, ILogger<PlanService> logger)
    {
        _planRepository = planRepository;
        _logger = logger;
    }

    public async Task<OperationResult<PlanResponse>> CreateAsync(CreatePlanRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var newPlan = new Plan
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                DuracionDias = request.DuracionMeses * 30, // Aproximación
                Estado = EstadoPlan.Activo
            };

            await _planRepository.AddAsync(newPlan, cancellationToken);
            await _planRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Plan {Id} creado exitosamente.", newPlan.Id);

            return OperationResult<PlanResponse>.Created(MapToResponse(newPlan));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear plan.");
            return OperationResult<PlanResponse>.BadRequest("Ocurrió un error al procesar la solicitud.");
        }
    }

    public async Task<OperationResult<PlanResponse>> UpdateAsync(Guid id, UpdatePlanRequest request, CancellationToken cancellationToken = default)
    {
        var existingPlan = await _planRepository.GetByIdAsync(id, false, cancellationToken);
        if (existingPlan == null)
        {
            return OperationResult<PlanResponse>.NotFound($"Plan con ID {id} no encontrado.");
        }

        existingPlan.Nombre = request.Nombre;
        existingPlan.Descripcion = request.Descripcion;
        existingPlan.Precio = request.Precio;
        existingPlan.DuracionDias = request.DuracionMeses * 30; // Aproximación
        existingPlan.Estado = request.Activo ? EstadoPlan.Activo : EstadoPlan.Inactivo;

        await _planRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Plan {Id} actualizado exitosamente.", id);

        return OperationResult<PlanResponse>.Ok(MapToResponse(existingPlan));
    }

    public async Task<OperationResult<PlanResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, false, cancellationToken);
        if (plan == null)
        {
            return OperationResult<PlanResponse>.NotFound($"Plan con ID {id} no encontrado.");
        }

        return OperationResult<PlanResponse>.Ok(MapToResponse(plan));
    }

    public async Task<OperationResult<IReadOnlyList<PlanResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var planes = await _planRepository.GetAllAsync(false, cancellationToken);
        var responses = planes.Select(MapToResponse).ToList();
        return OperationResult<IReadOnlyList<PlanResponse>>.Ok(responses);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _planRepository.SoftDeleteAsync(id, cancellationToken);
        if (!result)
        {
            return OperationResult<bool>.NotFound($"Plan con ID {id} no encontrado para eliminar.");
        }

        _logger.LogInformation("Plan {Id} marcado como eliminado.", id);
        return OperationResult<bool>.Ok(true);
    }

    private static PlanResponse MapToResponse(Plan plan)
    {
        return new PlanResponse
        {
            Id = plan.Id,
            Nombre = plan.Nombre,
            Descripcion = plan.Descripcion,
            Precio = plan.Precio,
            DuracionMeses = plan.DuracionDias / 30,
            Activo = plan.Estado == EstadoPlan.Activo,
            CreatedAtUtc = plan.CreatedAtUtc
        };
    }
}
