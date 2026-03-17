using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.Services;
using WebGimnasio.Api.Extensions;

namespace WebGimnasio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagosController : ControllerBase
{
    private readonly IPagoService _pagoService;

    public PagosController(IPagoService pagoService)
    {
        _pagoService = pagoService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePagoRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _pagoService.CreateAsync(request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _pagoService.GetByIdAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _pagoService.GetAllAsync(cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, 
        [FromBody] UpdatePagoRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _pagoService.UpdateAsync(id, request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _pagoService.DeleteAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }
}
