
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Pedidos.Commands.AsignarDomiciliario;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/pedidos")]
[Authorize]
public class AsignacionDomiciliarioController : ControllerBase
{
    private readonly AsignarDomiciliarioHandler _handler;

    public AsignacionDomiciliarioController(
        AsignarDomiciliarioHandler handler)
    {
        _handler = handler;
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

    // POST:
    // api/perfumerias/{perfumeriaId}/pedidos/{pedidoId}/asignar-domiciliario
    [HttpPost("{pedidoId:guid}/asignar-domiciliario")]
    public async Task<IActionResult> AsignarDomiciliario(
        Guid perfumeriaId,
        Guid pedidoId,
        [FromBody] AsignarDomiciliarioRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (request is null)
                return BadRequest(new { mensaje = "Los datos son obligatorios." });

            var usuarioId = ObtenerUsuarioAutenticado();

            var pedido = await _handler.EjecutarAsync(
                perfumeriaId,
                pedidoId,
                usuarioId,
                request.DomiciliarioId,
                cancellationToken);

            return Ok(new
            {
                mensaje = "El domiciliario fue asignado correctamente.",
                pedido.Id,
                pedido.NumeroPedido,
                pedido.Estado,
                domiciliarioId = pedido.Entrega!.DomiciliarioId,
                estadoEntrega = pedido.Entrega.Estado,
                fechaAsignacion = pedido.Entrega.FechaAsignacion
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

public sealed record AsignarDomiciliarioRequest(
    Guid DomiciliarioId);
