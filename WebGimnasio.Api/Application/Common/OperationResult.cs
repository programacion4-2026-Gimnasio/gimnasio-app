using System.Collections.Generic;

namespace WebGimnasio.Api.Application.Common
{
    public class OperationResult<T>
    {
        public bool Success { get; private set; }
        public int StatusCode { get; private set; }
        public string ErrorMessage { get; private set; } = string.Empty;
        public List<string> Errors { get; private set; } = new List<string>();
        public T? Result { get; private set; }
        public string? TraceId { get; private set; }
        public string? CorrelationId { get; private set; }

        private OperationResult() { }

        public static OperationResult<T> Ok(T result) =>
            new OperationResult<T> { Success = true, StatusCode = 200, Result = result };

        public static OperationResult<T> Created(T result) =>
            new OperationResult<T> { Success = true, StatusCode = 201, Result = result };

        public static OperationResult<T> NotFound(string message = "Resource not found.") =>
            new OperationResult<T> { Success = false, StatusCode = 404, ErrorMessage = message };

        public static OperationResult<T> BadRequest(string message, List<string>? errors = null) =>
            new OperationResult<T> { Success = false, StatusCode = 400, ErrorMessage = message, Errors = errors ?? new List<string>() };

        public static OperationResult<T> Conflict(string message) =>
            new OperationResult<T> { Success = false, StatusCode = 409, ErrorMessage = message };

        public static OperationResult<T> TooManyRequests(string message) =>
            new OperationResult<T> { Success = false, StatusCode = 429, ErrorMessage = message };

        public OperationResult<T> WithTraceId(string? traceId)
        {
            TraceId = traceId;
            return this;
        }

        public OperationResult<T> WithCorrelationId(string? correlationId)
        {
            CorrelationId = correlationId;
            return this;
        }
    }
}
