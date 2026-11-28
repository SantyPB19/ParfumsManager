
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Pedidos.Commands.GestionarPreparacionPedido;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/pedidos")]
[Authorize]
public class PreparacionPedidoController : ControllerBase
{
    private readonly GestionarPreparacionPedidoHandler _handler;

    public PreparacionPedidoController(
        GestionarPreparacionPedidoHandler handler)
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

    // POST: api/perfumerias/{perfumeriaId}/pedidos/{pedidoId}/iniciar-preparacion
    [HttpPost("{pedidoId:guid}/iniciar-preparacion")]
    public async Task<IActionResult> IniciarPreparacion(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var pedido = await _handler.IniciarPreparacionAsync(
                perfumeriaId,
                pedidoId,
                usuarioId,
                cancellationToken);

            return Ok(new
            {
                mensaje = "La preparación del pedido ha comenzado.",
                pedido.Id,
                pedido.NumeroPedido,
                pedido.Estado,
                pedido.FechaActualizacion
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

    // POST: api/perfumerias/{perfumeriaId}/pedidos/{pedidoId}/marcar-listo-para-recoger
    [HttpPost("{pedidoId:guid}/marcar-listo-para-recoger")]
    public async Task<IActionResult> MarcarListoParaRecoger(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var pedido = await _handler.MarcarListoParaRecogerAsync(
                perfumeriaId,
                pedidoId,
                usuarioId,
                cancellationToken);

            return Ok(new
            {
                mensaje = "El pedido está listo para ser recogido.",
                pedido.Id,
                pedido.NumeroPedido,
                pedido.Estado,
                pedido.FechaActualizacion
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
