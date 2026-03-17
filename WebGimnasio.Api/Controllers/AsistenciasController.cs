using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.Services;
using WebGimnasio.Api.Extensions;

namespace WebGimnasio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistenciasController : ControllerBase
{
    private readonly IAsistenciaService _asistenciaService;

    public AsistenciasController(IAsistenciaService asistenciaService)
    {
        _asistenciaService = asistenciaService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAsistenciaRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _asistenciaService.CreateAsync(request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _asistenciaService.GetByIdAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _asistenciaService.GetAllAsync(cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, 
        [FromBody] UpdateAsistenciaRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _asistenciaService.UpdateAsync(id, request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _asistenciaService.DeleteAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }
}
