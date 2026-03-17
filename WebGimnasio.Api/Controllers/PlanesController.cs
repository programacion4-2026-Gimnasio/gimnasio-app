using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.DTOs.Requests;
using WebGimnasio.Api.Application.Services;
using WebGimnasio.Api.Extensions;

namespace WebGimnasio.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanesController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlanesController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePlanRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _planService.CreateAsync(request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _planService.GetByIdAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _planService.GetAllAsync(cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, 
        [FromBody] UpdatePlanRequest request, 
        CancellationToken cancellationToken)
    {
        var result = await _planService.UpdateAsync(id, request, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var result = await _planService.DeleteAsync(id, cancellationToken);
        result.WithTraceId(HttpContext.TraceIdentifier)
              .WithCorrelationId(HttpContext.Items["X-Correlation-Id"]?.ToString());
        return result.ToActionResult();
    }
}
