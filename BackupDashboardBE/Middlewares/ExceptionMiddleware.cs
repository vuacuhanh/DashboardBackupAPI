using BackupDashboardBE.BLL.Exceptions;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace BackupDashboardBE.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (CoreException ex)
            {
                // Lỗi nghiệp vụ có chủ đích (Auth, Business…)
                _logger.LogWarning(ex, "Handled exception | Code: {ErrorCode} | Path: {Path}", ex.ErrorCode, context.Request.Path);
                await HandleCoreExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                // Lỗi không kiểm soát (bug)
                _logger.LogError(ex, "Unhandled exception | Path: {Path} | Method: {Method}", context.Request.Path, context.Request.Method);
                await HandleUnknownExceptionAsync(context, ex);
            }
        }

        private async Task HandleCoreExceptionAsync(HttpContext context, CoreException exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)exception.StatusCode;
            var traceId = context.TraceIdentifier;
            var response = new
            {
                success = false,
                errorCode = exception.ErrorCode,
                message = exception.Message,
                traceId
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }

        private async Task HandleUnknownExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                success = false,
                errorCode = ErrorCode.InternalServerError,
                message = "Internal server error",
                detail = _env.IsDevelopment() ? exception.Message : null
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }
    }
}
