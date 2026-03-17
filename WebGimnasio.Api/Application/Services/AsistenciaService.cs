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

public class AsistenciaService : IAsistenciaService
{
    private readonly IAsistenciaRepository _asistenciaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly ILogger<AsistenciaService> _logger;

    public AsistenciaService(
        IAsistenciaRepository asistenciaRepository,
        IClienteRepository clienteRepository,
        ILogger<AsistenciaService> logger)
    {
        _asistenciaRepository = asistenciaRepository;
        _clienteRepository = clienteRepository;
        _logger = logger;
    }

    public async Task<OperationResult<AsistenciaResponse>> CreateAsync(CreateAsistenciaRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var cliente = await _clienteRepository.GetByIdAsync(request.ClienteId, false, cancellationToken);
            if (cliente == null) return OperationResult<AsistenciaResponse>.NotFound("Cliente no encontrado para registrar asistencia.");

            var nuevaAsistencia = new Asistencia
            {
                ClienteId = request.ClienteId,
                FechaHoraEntrada = request.FechaHoraEntrada,
                FechaHoraSalida = null
            };

            await _asistenciaRepository.AddAsync(nuevaAsistencia, cancellationToken);
            await _asistenciaRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Asistencia {Id} registrada exitosamente.", nuevaAsistencia.Id);

            return OperationResult<AsistenciaResponse>.Created(MapToResponse(nuevaAsistencia));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear registro de asistencia.");
            return OperationResult<AsistenciaResponse>.BadRequest("Ocurrió un error al procesar la solicitud.");
        }
    }

    public async Task<OperationResult<AsistenciaResponse>> UpdateAsync(Guid id, UpdateAsistenciaRequest request, CancellationToken cancellationToken = default)
    {
        var existingAsistencia = await _asistenciaRepository.GetByIdAsync(id, false, cancellationToken);
        if (existingAsistencia == null)
        {
            return OperationResult<AsistenciaResponse>.NotFound($"Registro de asistencia con ID {id} no encontrado.");
        }

        existingAsistencia.FechaHoraSalida = request.FechaHoraSalida;

        await _asistenciaRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Asistencia {Id} actualizada (Salida registrada) exitosamente.", id);

        return OperationResult<AsistenciaResponse>.Ok(MapToResponse(existingAsistencia));
    }

    public async Task<OperationResult<AsistenciaResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asistencia = await _asistenciaRepository.GetByIdAsync(id, false, cancellationToken);
        if (asistencia == null)
        {
            return OperationResult<AsistenciaResponse>.NotFound($"Asistencia con ID {id} no encontrada.");
        }

        return OperationResult<AsistenciaResponse>.Ok(MapToResponse(asistencia));
    }

    public async Task<OperationResult<IReadOnlyList<AsistenciaResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var asistencias = await _asistenciaRepository.GetAllAsync(false, cancellationToken);
        var responses = asistencias.Select(MapToResponse).ToList();
        return OperationResult<IReadOnlyList<AsistenciaResponse>>.Ok(responses);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _asistenciaRepository.SoftDeleteAsync(id, cancellationToken);
        if (!result)
        {
            return OperationResult<bool>.NotFound($"Asistencia con ID {id} no encontrada para eliminar.");
        }

        _logger.LogInformation("Asistencia {Id} marcada como eliminada.", id);
        return OperationResult<bool>.Ok(true);
    }

    private static AsistenciaResponse MapToResponse(Asistencia asistencia)
    {
        return new AsistenciaResponse
        {
            Id = asistencia.Id,
            ClienteId = asistencia.ClienteId,
            FechaHoraEntrada = asistencia.FechaHoraEntrada,
            FechaHoraSalida = asistencia.FechaHoraSalida,
            CreatedAtUtc = asistencia.CreatedAtUtc
        };
    }
}
