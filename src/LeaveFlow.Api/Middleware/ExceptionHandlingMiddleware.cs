using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace LeaveFlow.Api.Middleware;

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
            _logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);

            var (status, title) = ex switch
            {
                ArgumentException => (HttpStatusCode.BadRequest, "Invalid Request"),
                KeyNotFoundException => (HttpStatusCode.NotFound, "Resource Not Found"),
                UnauthorizedAccessException => (HttpStatusCode.Forbidden, "Forbidden"),
                InvalidOperationException => (HttpStatusCode.Conflict, "Business Rule Conflict"),
                _ => (HttpStatusCode.InternalServerError, "Internal Server Error")
            };

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = (int)status,
                Title = title,
                Detail = status == HttpStatusCode.InternalServerError ? "An unexpected error occurred." : ex.Message,
                Instance = context.Request.Path
            };

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
