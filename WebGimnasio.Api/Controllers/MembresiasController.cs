using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.Services;
using WebGimnasio.Api.Extensions;

namespace WebGimnasio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembresiasController : ControllerBase
{
    private readonly IMembresiaService _membresiaService;

    public MembresiasController(IMembresiaService membresiaService)
    {
        _membresiaService = membresiaService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMembresiaRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _membresiaService.CreateAsync(request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _membresiaService.GetByIdAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _membresiaService.GetAllAsync(cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, 
        [FromBody] UpdateMembresiaRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _membresiaService.UpdateAsync(id, request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _membresiaService.DeleteAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }
}
