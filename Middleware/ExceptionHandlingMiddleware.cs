using System.Net;
using System.Text.Json;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;

namespace CLLearnLiteAPI.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILoggerManager logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILoggerManager _logger = logger;

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            var endpoint = httpContext.GetEndpoint();
            string controller = endpoint?.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>()?.ControllerName ?? "UnknownController";
            string action = endpoint?.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>()?.ActionName ?? "UnknownAction";
            _logger.LogLocationWithException($"{controller} => {action} =>", ex);
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
       
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new APIResponse<object>(
            HttpStatusCode.InternalServerError,
            "An unexpected error occurred.",
            error: exception.Message
        );

        var json = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(json);
    }
}