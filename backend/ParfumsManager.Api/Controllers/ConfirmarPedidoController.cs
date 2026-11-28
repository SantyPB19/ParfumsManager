
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Pedidos.Commands.ConfirmarPedido;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/pedidos")]
[Authorize]
public class ConfirmarPedidoController : ControllerBase
{
    private readonly ConfirmarPedidoHandler _handler;

    public ConfirmarPedidoController(ConfirmarPedidoHandler handler)
    {
        _handler = handler;
    }

    [HttpPost("{pedidoId:guid}/confirmar")]
    public async Task<IActionResult> Confirmar(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        try
        {
            var identificadorUsuario = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(identificadorUsuario, out var usuarioId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar al usuario autenticado."
                });
            }

            var pedido = await _handler.EjecutarAsync(
                perfumeriaId,
                pedidoId,
                usuarioId,
                cancellationToken);

            return Ok(new
            {
                mensaje = "Pedido confirmado correctamente.",
                pedido.Id,
                pedido.NumeroPedido,
                pedido.Estado,
                pedido.FechaConfirmacion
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
