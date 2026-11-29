using IPIC.Application.Common;
using IPIC.Domain.Exceptions;

namespace IPIC.WebAPI.Middleware;

/// <summary>Único lugar donde las excepciones se convierten en respuestas { "message": ... }.</summary>
public sealed class ApiErrorsMiddleware(RequestDelegate next, ILogger<ApiErrorsMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BusinessException ex)
        {
            if (ex.RetryAfterSeconds is { } seconds)
                context.Response.Headers.RetryAfter = seconds.ToString();

            await WriteAsync(context, ex.Status, ex.Message);
        }
        catch (DataSourceUnavailableException ex)
        {
            logger.LogError(ex, "Base de datos no disponible.");
            await WriteAsync(context, StatusCodes.Status503ServiceUnavailable,
                "No fue posible obtener la información porque no hay conexión con la base de datos. Intenta de nuevo.");
        }
        catch (DuplicateRecordException ex)
        {
            logger.LogWarning(ex, "Registro duplicado.");
            await WriteAsync(context, StatusCodes.Status409Conflict, ex.Message);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente canceló la petición: no hay a quién responder.
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado.");
            await WriteAsync(context, StatusCodes.Status500InternalServerError,
                "Ocurrió un error inesperado. Intenta de nuevo; si persiste, contacta al administrador.");
        }
    }

    private static async Task WriteAsync(HttpContext context, int status, string message)
    {
        if (context.Response.HasStarted) return;

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { message });
    }
}
