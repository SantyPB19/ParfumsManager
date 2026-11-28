
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ParfumsManager.Api.Middleware;

public sealed class ManejoExcepcionesMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ManejoExcepcionesMiddleware> _logger;

    public ManejoExcepcionesMiddleware(
        RequestDelegate next,
        ILogger<ManejoExcepcionesMiddleware> logger)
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
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente canceló la solicitud.
            // No es un error interno del servidor.
        }
        catch (Exception ex)
            when (EsViolacionIndiceUnico(ex))
        {
            _logger.LogWarning(
                ex,
                "Se produjo un conflicto de unicidad en la base de datos.");

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode =
                StatusCodes.Status409Conflict;

            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(
                new
                {
                    mensaje = "Ya existe un registro con esos datos."
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Se produjo un error inesperado en la API.");

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(
                new
                {
                    mensaje = "Ocurrió un error interno en el servidor."
                });
        }
    }

    private static bool EsViolacionIndiceUnico(
        Exception exception)
    {
        Exception? actual = exception;

        while (actual is not null)
        {
            if (actual is PostgresException postgres
                && postgres.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return true;
            }

            actual = actual.InnerException;
        }

        return false;
    }
}
