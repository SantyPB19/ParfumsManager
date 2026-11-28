
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Api.Contracts.Pedidos;
using ParfumsManager.Application.Features.Pedidos.Commands.CrearPedido;
using ParfumsManager.Application.Features.Pedidos.Queries.ObtenerPedidos;
using ParfumsManager.Application.Features.Pedidos.Queries.ObtenerPedidoPorId;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly CrearPedidoHandler _crearPedidoHandler;
    private readonly ObtenerPedidosHandler _obtenerPedidosHandler;
    private readonly ObtenerPedidoPorIdHandler _obtenerPedidoPorIdHandler;

    public PedidosController(
        CrearPedidoHandler crearPedidoHandler,
        ObtenerPedidosHandler obtenerPedidosHandler,
        ObtenerPedidoPorIdHandler obtenerPedidoPorIdHandler)
    {
        _crearPedidoHandler = crearPedidoHandler;
        _obtenerPedidosHandler = obtenerPedidosHandler;
        _obtenerPedidoPorIdHandler = obtenerPedidoPorIdHandler;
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

    private static object ConstruirRespuestaPedido(Pedido pedido)
    {
        return new
        {
            pedido.Id,
            pedido.PerfumeriaId,
            pedido.NumeroPedido,
            pedido.UsuarioCreadorId,
            pedido.ClienteUsuarioId,
            pedido.ClienteNombre,
            pedido.ClienteTelefono,
            pedido.ClienteCorreo,
            pedido.Subtotal,
            pedido.DescuentoTotal,
            pedido.CostoDomicilio,
            pedido.Total,
            pedido.Estado,
            pedido.MetodoPago,
            pedido.EstadoPago,
            pedido.VentaId,
            pedido.FechaCreacion,
            pedido.FechaActualizacion,
            pedido.FechaConfirmacion,
            pedido.FechaRecogida,
            pedido.FechaEntrega,
            pedido.FechaCancelacion,
            Detalles = pedido.Detalles.Select(d => new
            {
                d.Id,
                d.ProductoId,
                d.PresentacionId,
                d.Marca,
                d.NombreProducto,
                d.TipoPerfume,
                d.Concentracion,
                d.TipoPresentacion,
                d.VolumenMl,
                d.Cantidad,
                d.PrecioUnitario,
                d.DescuentoUnitario,
                d.Subtotal,
                d.Total
            })
        };
    }

    // POST: api/perfumerias/{perfumeriaId}/pedidos
    [HttpPost]
    public async Task<IActionResult> CrearPedido(
        Guid perfumeriaId,
        [FromBody] CrearPedidoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var command = new CrearPedidoCommand(
                perfumeriaId,
                usuarioId,
                request.ClienteUsuarioId,
                request.ClienteNombre,
                request.ClienteTelefono,
                request.ClienteCorreo,
                request.MetodoPago,
                request.CostoDomicilio,
                request.Direccion,
                request.Ciudad,
                request.Barrio,
                request.Indicaciones,
                request.Detalles.Select(x =>
                    new CrearPedidoDetalleCommand(
                        x.PresentacionId,
                        x.Cantidad,
                        x.DescuentoUnitario))
                    .ToList());

            var pedido = await _crearPedidoHandler.EjecutarAsync(
                command,
                cancellationToken);

            return Created(
                $"/api/perfumerias/{perfumeriaId}/pedidos/{pedido.Id}",
                ConstruirRespuestaPedido(pedido));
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

    // GET: api/perfumerias/{perfumeriaId}/pedidos
    // GET: api/perfumerias/{perfumeriaId}/pedidos?estado=Confirmado
    [HttpGet]
    public async Task<IActionResult> ObtenerPedidos(
        Guid perfumeriaId,
        [FromQuery] EstadoPedido? estado,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var pedidos = await _obtenerPedidosHandler.EjecutarAsync(
                perfumeriaId,
                usuarioId,
                estado,
                cancellationToken);

            return Ok(pedidos.Select(ConstruirRespuestaPedido));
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

    // GET: api/perfumerias/{perfumeriaId}/pedidos/{pedidoId}
    [HttpGet("{pedidoId:guid}")]
    public async Task<IActionResult> ObtenerPedidoPorId(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var pedido = await _obtenerPedidoPorIdHandler.EjecutarAsync(
                perfumeriaId,
                pedidoId,
                usuarioId,
                cancellationToken);

            return Ok(ConstruirRespuestaPedido(pedido));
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
}
