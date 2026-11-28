
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Api.Contracts.Inventario;
using ParfumsManager.Application.Features.Inventario.Commands.AjustarExistencias;
using ParfumsManager.Application.Features.Inventario.Commands.RegistrarEntrada;
using ParfumsManager.Application.Features.Inventario.Commands.RegistrarSalida;
using ParfumsManager.Application.Features.Inventario.Queries.ObtenerInventario;
using ParfumsManager.Application.Features.Inventario.Queries.ObtenerMovimientos;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/inventario")]
[Authorize]
public class InventarioController : ControllerBase
{
    private readonly ObtenerInventarioHandler _obtenerInventarioHandler;
    private readonly ObtenerMovimientosHandler _obtenerMovimientosHandler;
    private readonly RegistrarEntradaHandler _registrarEntradaHandler;
    private readonly RegistrarSalidaHandler _registrarSalidaHandler;
    private readonly AjustarExistenciasHandler _ajustarExistenciasHandler;

    public InventarioController(
        ObtenerInventarioHandler obtenerInventarioHandler,
        ObtenerMovimientosHandler obtenerMovimientosHandler,
        RegistrarEntradaHandler registrarEntradaHandler,
        RegistrarSalidaHandler registrarSalidaHandler,
        AjustarExistenciasHandler ajustarExistenciasHandler)
    {
        _obtenerInventarioHandler = obtenerInventarioHandler;
        _obtenerMovimientosHandler = obtenerMovimientosHandler;
        _registrarEntradaHandler = registrarEntradaHandler;
        _registrarSalidaHandler = registrarSalidaHandler;
        _ajustarExistenciasHandler = ajustarExistenciasHandler;
    }

    private Guid ObtenerUsuarioAutenticado()
    {
        var identificadorUsuario = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(identificadorUsuario, out var usuarioId))
        {
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario autenticado.");
        }

        return usuarioId;
    }

    // GET: api/perfumerias/{perfumeriaId}/inventario
    [HttpGet]
    public async Task<IActionResult> ObtenerInventario(
        Guid perfumeriaId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var inventario =
                await _obtenerInventarioHandler.HandleAsync(
                    new ObtenerInventarioQuery(
                        perfumeriaId,
                        usuarioId),
                    cancellationToken);

            return Ok(inventario);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // GET: api/perfumerias/{perfumeriaId}/inventario/{presentacionId}/movimientos
    [HttpGet("{presentacionId:guid}/movimientos")]
    public async Task<IActionResult> ObtenerMovimientos(
        Guid perfumeriaId,
        Guid presentacionId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var movimientos =
                await _obtenerMovimientosHandler.HandleAsync(
                    new ObtenerMovimientosQuery(
                        perfumeriaId,
                        presentacionId,
                        usuarioId),
                    cancellationToken);

            return Ok(movimientos);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // POST: api/perfumerias/{perfumeriaId}/inventario/{presentacionId}/entradas
    [HttpPost("{presentacionId:guid}/entradas")]
    public async Task<IActionResult> RegistrarEntrada(
        Guid perfumeriaId,
        Guid presentacionId,
        [FromBody] RegistrarEntradaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            await _registrarEntradaHandler.HandleAsync(
                new RegistrarEntradaCommand(
                    perfumeriaId,
                    presentacionId,
                    usuarioId,
                    request.Cantidad,
                    request.Motivo),
                cancellationToken);

            return Ok(new
            {
                mensaje = "Entrada de inventario registrada correctamente."
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    // POST: api/perfumerias/{perfumeriaId}/inventario/{presentacionId}/salidas
    [HttpPost("{presentacionId:guid}/salidas")]
    public async Task<IActionResult> RegistrarSalida(
        Guid perfumeriaId,
        Guid presentacionId,
        [FromBody] RegistrarSalidaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            await _registrarSalidaHandler.HandleAsync(
                new RegistrarSalidaCommand(
                    perfumeriaId,
                    presentacionId,
                    usuarioId,
                    request.Cantidad,
                    request.Motivo),
                cancellationToken);

            return Ok(new
            {
                mensaje = "Salida de inventario registrada correctamente."
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    // PUT: api/perfumerias/{perfumeriaId}/inventario/{presentacionId}/existencias
    [HttpPut("{presentacionId:guid}/existencias")]
    public async Task<IActionResult> AjustarExistencias(
        Guid perfumeriaId,
        Guid presentacionId,
        [FromBody] AjustarExistenciasRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            await _ajustarExistenciasHandler.HandleAsync(
                new AjustarExistenciasCommand(
                    perfumeriaId,
                    presentacionId,
                    usuarioId,
                    request.UnidadesNuevas,
                    request.Motivo),
                cancellationToken);

            return Ok(new
            {
                mensaje = "Existencias ajustadas correctamente."
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }
}
