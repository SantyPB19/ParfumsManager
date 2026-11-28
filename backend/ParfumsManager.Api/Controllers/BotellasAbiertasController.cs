using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Inventario.Commands.AbrirBotella;
using ParfumsManager.Application.Features.Inventario.Queries.ObtenerBotellasAbiertas;
using ParfumsManager.Application.Features.Inventario.Queries.ObtenerHistorialBotellaAbierta;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/botellas-abiertas")]
[Authorize]
public class BotellasAbiertasController : ControllerBase
{
    private readonly AbrirBotellaHandler _abrirBotellaHandler;
    private readonly ObtenerBotellasAbiertasHandler _obtenerBotellasAbiertasHandler;
    private readonly ObtenerHistorialBotellaAbiertaHandler _obtenerHistorialHandler;

    public BotellasAbiertasController(
        AbrirBotellaHandler abrirBotellaHandler,
        ObtenerBotellasAbiertasHandler obtenerBotellasAbiertasHandler,
        ObtenerHistorialBotellaAbiertaHandler obtenerHistorialHandler)
    {
        _abrirBotellaHandler = abrirBotellaHandler;
        _obtenerBotellasAbiertasHandler = obtenerBotellasAbiertasHandler;
        _obtenerHistorialHandler = obtenerHistorialHandler;
    }

    private Guid ObtenerUsuarioAutenticado()
    {
        var identificadorUsuario =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(identificadorUsuario, out var usuarioId))
        {
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario autenticado.");
        }

        return usuarioId;
    }

    // GET: api/perfumerias/{perfumeriaId}/botellas-abiertas
    [HttpGet]
    public async Task<IActionResult> ObtenerBotellasAbiertas(
        Guid perfumeriaId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var botellas = await _obtenerBotellasAbiertasHandler.HandleAsync(
                new ObtenerBotellasAbiertasQuery(
                    perfumeriaId,
                    usuarioId),
                cancellationToken);

            return Ok(botellas);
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

    // GET: api/perfumerias/{perfumeriaId}/botellas-abiertas/{botellaAbiertaId}/historial
    [HttpGet("{botellaAbiertaId:guid}/historial")]
    public async Task<IActionResult> ObtenerHistorialBotellaAbierta(
        Guid perfumeriaId,
        Guid botellaAbiertaId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var historial = await _obtenerHistorialHandler.HandleAsync(
                new ObtenerHistorialBotellaAbiertaQuery(
                    perfumeriaId,
                    botellaAbiertaId,
                    usuarioId),
                cancellationToken);

            return Ok(historial);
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

    // POST: api/perfumerias/{perfumeriaId}/botellas-abiertas/{presentacionId}/abrir
    [HttpPost("{presentacionId:guid}/abrir")]
    public async Task<IActionResult> AbrirBotella(
        Guid perfumeriaId,
        Guid presentacionId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            await _abrirBotellaHandler.HandleAsync(
                new AbrirBotellaCommand(
                    perfumeriaId,
                    presentacionId,
                    usuarioId),
                cancellationToken);

            return Ok(new
            {
                mensaje = "Botella abierta correctamente. Se descontó un frasco completo del inventario."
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