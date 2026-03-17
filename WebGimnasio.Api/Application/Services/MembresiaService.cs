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

public class MembresiaService : IMembresiaService
{
    private readonly IMembresiaRepository _membresiaRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly ILogger<MembresiaService> _logger;

    public MembresiaService(
        IMembresiaRepository membresiaRepository,
        IPlanRepository planRepository,
        IClienteRepository clienteRepository,
        ILogger<MembresiaService> logger)
    {
        _membresiaRepository = membresiaRepository;
        _planRepository = planRepository;
        _clienteRepository = clienteRepository;
        _logger = logger;
    }

    public async Task<OperationResult<MembresiaResponse>> CreateAsync(CreateMembresiaRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var plan = await _planRepository.GetByIdAsync(request.PlanId, false, cancellationToken);
            if (plan == null) return OperationResult<MembresiaResponse>.NotFound("Plan especificado no encontrado.");
            
            var cliente = await _clienteRepository.GetByIdAsync(request.ClienteId, false, cancellationToken);
            if (cliente == null) return OperationResult<MembresiaResponse>.NotFound("Cliente especificado no encontrado.");

            var nuevaMembresia = new Membresia
            {
                ClienteId = request.ClienteId,
                PlanId = request.PlanId,
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaInicio.AddDays(plan.DuracionDias),
                Estado = EstadoMembresia.Activa
            };

            await _membresiaRepository.AddAsync(nuevaMembresia, cancellationToken);
            await _membresiaRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Membresia {Id} creada exitosamente.", nuevaMembresia.Id);

            return OperationResult<MembresiaResponse>.Created(MapToResponse(nuevaMembresia));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear membresía.");
            return OperationResult<MembresiaResponse>.BadRequest("Ocurrió un error al procesar la solicitud.");
        }
    }

    public async Task<OperationResult<MembresiaResponse>> UpdateAsync(Guid id, UpdateMembresiaRequest request, CancellationToken cancellationToken = default)
    {
        var existingMembresia = await _membresiaRepository.GetByIdAsync(id, false, cancellationToken);
        if (existingMembresia == null)
        {
            return OperationResult<MembresiaResponse>.NotFound($"Membresia con ID {id} no encontrada.");
        }

        existingMembresia.FechaInicio = request.FechaInicio;
        existingMembresia.FechaFin = request.FechaFin;
        existingMembresia.Estado = (EstadoMembresia)request.Estado;

        await _membresiaRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Membresia {Id} actualizada exitosamente.", id);

        return OperationResult<MembresiaResponse>.Ok(MapToResponse(existingMembresia));
    }

    public async Task<OperationResult<MembresiaResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var membresia = await _membresiaRepository.GetByIdAsync(id, false, cancellationToken);
        if (membresia == null)
        {
            return OperationResult<MembresiaResponse>.NotFound($"Membresia con ID {id} no encontrada.");
        }

        return OperationResult<MembresiaResponse>.Ok(MapToResponse(membresia));
    }

    public async Task<OperationResult<IReadOnlyList<MembresiaResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var membresias = await _membresiaRepository.GetAllAsync(false, cancellationToken);
        var responses = membresias.Select(MapToResponse).ToList();
        return OperationResult<IReadOnlyList<MembresiaResponse>>.Ok(responses);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _membresiaRepository.SoftDeleteAsync(id, cancellationToken);
        if (!result)
        {
            return OperationResult<bool>.NotFound($"Membresia con ID {id} no encontrada para eliminar.");
        }

        _logger.LogInformation("Membresia {Id} marcada como eliminada.", id);
        return OperationResult<bool>.Ok(true);
    }

    private static MembresiaResponse MapToResponse(Membresia membresia)
    {
        return new MembresiaResponse
        {
            Id = membresia.Id,
            ClienteId = membresia.ClienteId,
            PlanId = membresia.PlanId,
            FechaInicio = membresia.FechaInicio,
            FechaFin = membresia.FechaFin,
            Estado = (int)membresia.Estado,
            CreatedAtUtc = membresia.CreatedAtUtc
        };
    }
}
