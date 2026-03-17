using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.Services;
using WebGimnasio.Api.Extensions;

namespace WebGimnasio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateClienteRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _clienteService.CreateAsync(request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _clienteService.GetByIdAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _clienteService.GetAllAsync(cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, 
        [FromBody] UpdateClienteRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _clienteService.UpdateAsync(id, request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _clienteService.DeleteAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }
}
