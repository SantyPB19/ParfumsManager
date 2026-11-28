using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Pedidos.Commands.RegistrarRecogidaPedido;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/perfumerias/{perfumeriaId:guid}/pedidos")]
public sealed class RecogidaPedidoController : ControllerBase
{
    private readonly RegistrarRecogidaPedidoHandler _handler;

    public RecogidaPedidoController(
        RegistrarRecogidaPedidoHandler handler)
    {
        _handler = handler;
    }

    [HttpPost("{pedidoId:guid}/recoger")]
    public async Task<IActionResult> RegistrarRecogida(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        var usuarioIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(usuarioIdClaim, out var domiciliarioId))
        {
            return Unauthorized(new
            {
                mensaje = "No fue posible identificar al usuario autenticado."
            });
        }

        try
        {
            var venta = await _handler.EjecutarAsync(
                perfumeriaId,
                pedidoId,
                domiciliarioId,
                cancellationToken);

            return Ok(new
            {
                mensaje = "La recogida se registró correctamente.",
                venta = new
                {
                    venta.Id,
                    venta.PerfumeriaId,
                    venta.UsuarioId,
                    venta.FechaVenta,
                    venta.Subtotal,
                    venta.DescuentoTotal,
                    venta.Total
                }
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                mensaje = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensaje = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensaje = ex.Message
            });
        }
    }
}