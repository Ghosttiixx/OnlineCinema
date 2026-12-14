using System.Net;
using System.Text.Json;

namespace OnlineCinema.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка під час виконання запиту");
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = ex switch
            {
                KeyNotFoundException => (int)HttpStatusCode.NotFound,          // 404
                UnauthorizedAccessException => (int)HttpStatusCode.Forbidden, // 403
                InvalidOperationException => (int)HttpStatusCode.BadRequest,  // 400
                _ => (int)HttpStatusCode.InternalServerError                  // 500
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = ex.Message }));
        }
    }
}