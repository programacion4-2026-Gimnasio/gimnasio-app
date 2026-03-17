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

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ILogger<ClienteService> _logger;

    public ClienteService(IClienteRepository clienteRepository, ILogger<ClienteService> logger)
    {
        _clienteRepository = clienteRepository;
        _logger = logger;
    }

    public async Task<OperationResult<ClienteResponse>> CreateAsync(CreateClienteRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var newCliente = new Cliente
            {
                Documento = request.Documento,
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Email = request.Email,
                Telefono = request.Telefono,
                Estado = EstadoCliente.Activo
            };

            await _clienteRepository.AddAsync(newCliente, cancellationToken);
            await _clienteRepository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Cliente {Id} creado exitosamente.", newCliente.Id);

            return OperationResult<ClienteResponse>.Created(MapToResponse(newCliente));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear cliente.");
            return OperationResult<ClienteResponse>.BadRequest("Ocurrió un error al procesar la solicitud.");
        }
    }

    public async Task<OperationResult<ClienteResponse>> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken cancellationToken = default)
    {
        var existingCliente = await _clienteRepository.GetByIdAsync(id, false, cancellationToken);
        if (existingCliente == null)
        {
            return OperationResult<ClienteResponse>.NotFound($"Cliente con ID {id} no encontrado.");
        }

        existingCliente.Nombre = request.Nombre;
        existingCliente.Apellido = request.Apellido;
        existingCliente.Email = request.Email;
        existingCliente.Telefono = request.Telefono;
        existingCliente.Estado = (EstadoCliente)request.Estado;

        await _clienteRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Cliente {Id} actualizado exitosamente.", id);

        return OperationResult<ClienteResponse>.Ok(MapToResponse(existingCliente));
    }

    public async Task<OperationResult<ClienteResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdAsync(id, false, cancellationToken);
        if (cliente == null)
        {
            return OperationResult<ClienteResponse>.NotFound($"Cliente con ID {id} no encontrado.");
        }

        return OperationResult<ClienteResponse>.Ok(MapToResponse(cliente));
    }

    public async Task<OperationResult<IReadOnlyList<ClienteResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await _clienteRepository.GetAllAsync(false, cancellationToken);
        var responses = clientes.Select(MapToResponse).ToList();
        return OperationResult<IReadOnlyList<ClienteResponse>>.Ok(responses);
    }

    public async Task<OperationResult<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _clienteRepository.SoftDeleteAsync(id, cancellationToken);
        if (!result)
        {
            return OperationResult<bool>.NotFound($"Cliente con ID {id} no encontrado para eliminar.");
        }

        _logger.LogInformation("Cliente {Id} marcado como eliminado.", id);
        return OperationResult<bool>.Ok(true);
    }

    private static ClienteResponse MapToResponse(Cliente cliente)
    {
        return new ClienteResponse
        {
            Id = cliente.Id,
            Documento = cliente.Documento,
            Nombre = cliente.Nombre,
            Apellido = cliente.Apellido,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            Estado = (int)cliente.Estado,
            CreatedAtUtc = cliente.CreatedAtUtc
        };
    }
}
