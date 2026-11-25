
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Api.Contracts.Perfumerias;
using ParfumsManager.Application.Features.Perfumerias.Commands;
using ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;
using ParfumsManager.Application.Features.Perfumerias.Commands.Miembros;
using ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMisPerfumerias;
using ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMiembrosPerfumeria;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias")]
[Authorize]
public class PerfumeriasController : ControllerBase
{
    private readonly CrearPerfumeriaHandler _crearPerfumeriaHandler;
    private readonly ObtenerMisPerfumeriasHandler _obtenerMisPerfumeriasHandler;
    private readonly ObtenerMiembrosPerfumeriaHandler _obtenerMiembrosHandler;
    private readonly CrearInvitacionHandler _crearInvitacionHandler;
    private readonly CancelarInvitacionHandler _cancelarInvitacionHandler;
    private readonly AceptarInvitacionHandler _aceptarInvitacionHandler;
    private readonly RechazarInvitacionHandler _rechazarInvitacionHandler;
    private readonly GestionarMembresiaHandler _gestionarMembresiaHandler;

    public PerfumeriasController(
        CrearPerfumeriaHandler crearPerfumeriaHandler,
        ObtenerMisPerfumeriasHandler obtenerMisPerfumeriasHandler,
        ObtenerMiembrosPerfumeriaHandler obtenerMiembrosHandler,
        CrearInvitacionHandler crearInvitacionHandler,
        CancelarInvitacionHandler cancelarInvitacionHandler,
        AceptarInvitacionHandler aceptarInvitacionHandler,
        RechazarInvitacionHandler rechazarInvitacionHandler,
        GestionarMembresiaHandler gestionarMembresiaHandler)
    {
        _crearPerfumeriaHandler = crearPerfumeriaHandler;
        _obtenerMisPerfumeriasHandler = obtenerMisPerfumeriasHandler;
        _obtenerMiembrosHandler = obtenerMiembrosHandler;
        _crearInvitacionHandler = crearInvitacionHandler;
        _cancelarInvitacionHandler = cancelarInvitacionHandler;
        _aceptarInvitacionHandler = aceptarInvitacionHandler;
        _rechazarInvitacionHandler = rechazarInvitacionHandler;
        _gestionarMembresiaHandler = gestionarMembresiaHandler;
    }

    private Guid ObtenerUsuarioAutenticado()
    {
        var identificadorUsuario = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(identificadorUsuario, out var usuarioId))
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario autenticado.");

        return usuarioId;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearPerfumeriaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var perfumeriaId = await _crearPerfumeriaHandler.HandleAsync(
                new CrearPerfumeriaCommand(
                    request.NombreComercial,
                    request.Slug,
                    usuarioId),
                cancellationToken);

            return StatusCode(StatusCodes.Status201Created, new
            {
                id = perfumeriaId,
                mensaje = "Perfumería creada correctamente."
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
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

    [HttpGet("mis-perfumerias")]
    public async Task<IActionResult> ObtenerMisPerfumerias(
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var perfumerias = await _obtenerMisPerfumeriasHandler.HandleAsync(
                new ObtenerMisPerfumeriasQuery(usuarioId),
                cancellationToken);

            return Ok(perfumerias);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
    }

    [HttpGet("{perfumeriaId:guid}/miembros")]
    public async Task<IActionResult> ObtenerMiembros(
        Guid perfumeriaId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var miembros = await _obtenerMiembrosHandler.HandleAsync(
                new ObtenerMiembrosPerfumeriaQuery(
                    perfumeriaId,
                    usuarioId),
                cancellationToken);

            return Ok(miembros);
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

    [HttpPost("{perfumeriaId:guid}/invitaciones")]
    public async Task<IActionResult> CrearInvitacion(
        Guid perfumeriaId,
        [FromBody] CrearInvitacionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            if (!Enum.TryParse<RolPerfumeria>(
                    request.Rol,
                    ignoreCase: true,
                    out var rol))
            {
                return BadRequest(new
                {
                    mensaje = "El rol indicado no es válido."
                });
            }

            if (!Enum.IsDefined(rol) ||
                rol == RolPerfumeria.Propietario)
            {
                return BadRequest(new
                {
                    mensaje = "No se puede asignar el rol de propietario mediante una invitación."
                });
            }

            var resultado = await _crearInvitacionHandler.HandleAsync(
                new CrearInvitacionCommand(
                    perfumeriaId,
                    usuarioId,
                    request.Correo,
                    rol),
                cancellationToken);

            return StatusCode(StatusCodes.Status201Created, new
            {
                mensaje = "Invitación creada correctamente.",
                invitacion = resultado
            });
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
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{perfumeriaId:guid}/invitaciones/{invitacionId:guid}")]
    public async Task<IActionResult> CancelarInvitacion(
        Guid perfumeriaId,
        Guid invitacionId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var cancelada = await _cancelarInvitacionHandler.HandleAsync(
                new CancelarInvitacionCommand(
                    perfumeriaId,
                    invitacionId,
                    usuarioId),
                cancellationToken);

            if (!cancelada)
            {
                return Conflict(new
                {
                    mensaje = "La invitación ya había vencido y se marcó como expirada."
                });
            }

            return Ok(new
            {
                mensaje = "Invitación cancelada correctamente.",
                invitacionId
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

    [HttpPost("invitaciones/aceptar")]
    public async Task<IActionResult> AceptarInvitacion(
        [FromBody] ResponderInvitacionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var perfumeriaId =
                await _aceptarInvitacionHandler.HandleAsync(
                    new AceptarInvitacionCommand(
                        request.Token,
                        usuarioId),
                    cancellationToken);

            return Ok(new
            {
                mensaje = "Te has unido correctamente a la perfumería.",
                perfumeriaId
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

    [HttpPost("invitaciones/rechazar")]
    public async Task<IActionResult> RechazarInvitacion(
        [FromBody] ResponderInvitacionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var perfumeriaId =
                await _rechazarInvitacionHandler.HandleAsync(
                    new RechazarInvitacionCommand(
                        request.Token,
                        usuarioId),
                    cancellationToken);

            return Ok(new
            {
                mensaje = "Has rechazado la invitación.",
                perfumeriaId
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

    [HttpPut("{perfumeriaId:guid}/miembros/{usuarioId:guid}/rol")]
    public Task<IActionResult> CambiarRolMiembro(
        Guid perfumeriaId,
        Guid usuarioId,
        [FromBody] CambiarRolMiembroRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<RolPerfumeria>(
                request.Rol,
                ignoreCase: true,
                out var nuevoRol) ||
            !Enum.IsDefined(nuevoRol))
        {
            return Task.FromResult<IActionResult>(BadRequest(new
            {
                mensaje = "El rol indicado no es válido."
            }));
        }

        return EjecutarGestionMembresia(
            perfumeriaId,
            usuarioId,
            AccionGestionMembresia.CambiarRol,
            nuevoRol,
            cancellationToken);
    }

    [HttpPost("{perfumeriaId:guid}/miembros/{usuarioId:guid}/suspender")]
    public Task<IActionResult> SuspenderMiembro(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        return EjecutarGestionMembresia(
            perfumeriaId,
            usuarioId,
            AccionGestionMembresia.Suspender,
            null,
            cancellationToken);
    }

    [HttpPost("{perfumeriaId:guid}/miembros/{usuarioId:guid}/reactivar")]
    public Task<IActionResult> ReactivarMiembro(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        return EjecutarGestionMembresia(
            perfumeriaId,
            usuarioId,
            AccionGestionMembresia.Reactivar,
            null,
            cancellationToken);
    }

    [HttpDelete("{perfumeriaId:guid}/miembros/{usuarioId:guid}")]
    public Task<IActionResult> RetirarMiembro(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        return EjecutarGestionMembresia(
            perfumeriaId,
            usuarioId,
            AccionGestionMembresia.Retirar,
            null,
            cancellationToken);
    }

    private async Task<IActionResult> EjecutarGestionMembresia(
        Guid perfumeriaId,
        Guid usuarioObjetivoId,
        AccionGestionMembresia accion,
        RolPerfumeria? nuevoRol,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioSolicitanteId = ObtenerUsuarioAutenticado();

            await _gestionarMembresiaHandler.HandleAsync(
                new GestionarMembresiaCommand(
                    perfumeriaId,
                    usuarioObjetivoId,
                    usuarioSolicitanteId,
                    accion,
                    nuevoRol),
                cancellationToken);

            var mensaje = accion switch
            {
                AccionGestionMembresia.CambiarRol =>
                    "Rol del miembro actualizado correctamente.",
                AccionGestionMembresia.Suspender =>
                    "Membresía suspendida correctamente.",
                AccionGestionMembresia.Reactivar =>
                    "Membresía reactivada correctamente.",
                AccionGestionMembresia.Retirar =>
                    "Miembro retirado de la perfumería correctamente.",
                _ => "Operación completada correctamente."
            };

            return Ok(new
            {
                mensaje,
                perfumeriaId,
                usuarioId = usuarioObjetivoId,
                accion = accion.ToString(),
                rol = nuevoRol?.ToString()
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
