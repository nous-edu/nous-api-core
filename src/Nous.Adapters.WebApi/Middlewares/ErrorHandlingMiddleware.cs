using Microsoft.AspNetCore.Mvc;
using Nous.Domain.Common;

namespace Nous.Adapters.WebApi.Middlewares;

/// <summary>Convierte los errores en respuestas JSON (ProblemDetails) iguales para toda la API.</summary>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainException ex)
        {
            var status = ex.Code == "invalid_credentials"
                ? StatusCodes.Status401Unauthorized
                : StatusCodes.Status400BadRequest;
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Type = ex.Code, Title = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = 500, Title = "Error interno del servidor" });
        }
    }
}
