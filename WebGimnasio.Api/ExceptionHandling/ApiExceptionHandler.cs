using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.Common;

namespace WebGimnasio.Api.ExceptionHandling;

public class ApiExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Ocurrió una excepción no manejada: {Message}", exception.Message);

        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        var correlationId = httpContext.Items.TryGetValue("X-Correlation-Id", out var value) 
            ? value?.ToString() 
            : null;

        var result = OperationResult<object>.BadRequest("Ocurrió un error interno en el servidor.")
            .WithTraceId(traceId)
            .WithCorrelationId(correlationId);

        httpContext.Response.StatusCode = 500;
        await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);
        
        return true;
    }
}
