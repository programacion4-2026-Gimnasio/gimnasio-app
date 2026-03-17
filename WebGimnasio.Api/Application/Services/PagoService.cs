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

public class PagoService : IPagoService
{
    private readonly IPagoRepository _pagoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IMembresiaRepository _membresiaRepository;
    private readonly ILogger<PagoService> _logger;

    public PagoService(
        IPagoRepository pagoRepository,
        IClienteRepository clienteRepository,
        IMembresiaRepository membresiaRepository,
        ILogger<PagoService> logger)
    {
        _pagoRepository = pagoRepository;
        _clienteRepository = clienteRepository;
        _membresiaRepository = membresiaRepository;
        _logger = logger;
    }

    public async Task<OperationResult<PagoResponse>> CreateAsync(CreatePagoRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var cliente = await _clienteRepository.GetByIdAsync(request.ClienteId, false, cancellationToken);
            if (cliente == null) return OperationResult<PagoResponse>.NotFound("Cliente no encontrado.");

            var membresia = await _membresiaRepository.GetByIdAsync(request.MembresiaId, false, cancellationToken);
            if (membresia == null) return OperationResult<PagoResponse>.NotFound("Membresia no encontrada.");

            var nuevoPago = new Pago
            {
                ClienteId = request.ClienteId,
                MembresiaId = request.MembresiaId,
                Monto = request.Monto,
                FechaPago = DateTime.UtcNow,
                MetodoPago = request.MetodoPago,
                Estado = EstadoPago.Completado
            };

            await _pagoRepository.AddAsync(nuevoPago, cancellationToken);
            await _pagoRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Pago {Id} registrado exitosamente.", nuevoPago.Id);

            return OperationResult<PagoResponse>.Created(MapToResponse(nuevoPago));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear pago.");
            return OperationResult<PagoResponse>.BadRequest("Ocurrió un error al procesar el pago.");
        }
    }

    public async Task<OperationResult<PagoResponse>> UpdateAsync(Guid id, UpdatePagoRequest request, CancellationToken cancellationToken = default)
    {
        var existingPago = await _pagoRepository.GetByIdAsync(id, false, cancellationToken);
        if (existingPago == null)
        {
            return OperationResult<PagoResponse>.NotFound($"Pago con ID {id} no encontrado.");
        }

        existingPago.Monto = request.Monto;
        existingPago.MetodoPago = request.MetodoPago;
        existingPago.Estado = (EstadoPago)request.Estado;

        await _pagoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pago {Id} actualizado exitosamente.", id);

        return OperationResult<PagoResponse>.Ok(MapToResponse(existingPago));
    }

    public async Task<OperationResult<PagoResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var pago = await _pagoRepository.GetByIdAsync(id, false, cancellationToken);
        if (pago == null)
        {
            return OperationResult<PagoResponse>.NotFound($"Pago con ID {id} no encontrado.");
        }

        return OperationResult<PagoResponse>.Ok(MapToResponse(pago));
    }

    public async Task<OperationResult<IReadOnlyList<PagoResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var pagos = await _pagoRepository.GetAllAsync(false, cancellationToken);
        var responses = pagos.Select(MapToResponse).ToList();
        return OperationResult<IReadOnlyList<PagoResponse>>.Ok(responses);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _pagoRepository.SoftDeleteAsync(id, cancellationToken);
        if (!result)
        {
            return OperationResult<bool>.NotFound($"Pago con ID {id} no encontrado para eliminar.");
        }

        _logger.LogInformation("Pago {Id} marcado como eliminado.", id);
        return OperationResult<bool>.Ok(true);
    }

    private static PagoResponse MapToResponse(Pago pago)
    {
        return new PagoResponse
        {
            Id = pago.Id,
            ClienteId = pago.ClienteId,
            MembresiaId = pago.MembresiaId,
            Monto = pago.Monto,
            FechaPago = pago.FechaPago,
            MetodoPago = pago.MetodoPago,
            Estado = (int)pago.Estado,
            CreatedAtUtc = pago.CreatedAtUtc
        };
    }
}
