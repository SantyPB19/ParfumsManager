using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Ventas.Commands.RegistrarVenta;
using ParfumsManager.Application.Features.Ventas.Queries.ObtenerHistorialVentas;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/ventas")]
[Authorize]
public class VentasController : ControllerBase
{
    private readonly RegistrarVentaHandler _registrarVentaHandler;
    private readonly ObtenerHistorialVentasHandler _obtenerHistorialHandler;

    public VentasController(
        RegistrarVentaHandler registrarVentaHandler,
        ObtenerHistorialVentasHandler obtenerHistorialHandler)
    {
        _registrarVentaHandler = registrarVentaHandler;
        _obtenerHistorialHandler = obtenerHistorialHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(
        Guid perfumeriaId,
        [FromBody] RegistrarVentaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized(new
            {
                mensaje = "No fue posible identificar al usuario autenticado."
            });
        }

        var command = new RegistrarVentaCommand(
            perfumeriaId,
            usuarioId.Value,
            request.Detalles.Select(d =>
                new RegistrarVentaDetalleCommand(
                    d.PresentacionId,
                    d.Cantidad)).ToList(),
            request.Descuentos?.Select(d =>
                new DescuentoVentaCommand(
                    d.PresentacionId,
                    d.DescuentoUnitario)).ToList());

        try
        {
            var venta = await _registrarVentaHandler.EjecutarAsync(
                command,
                cancellationToken);

            return Ok(new
            {
                venta.Id,
                venta.PerfumeriaId,
                venta.UsuarioId,
                venta.FechaVenta,
                venta.Subtotal,
                venta.DescuentoTotal,
                venta.Total,
                detalles = venta.Detalles.Select(d => new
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
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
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
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerHistorial(
        Guid perfumeriaId,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObtenerUsuarioId();

        if (usuarioId is null)
        {
            return Unauthorized(new
            {
                mensaje = "No fue posible identificar al usuario autenticado."
            });
        }

        var query = new ObtenerHistorialVentasQuery(
            perfumeriaId,
            usuarioId.Value,
            desde,
            hasta);

        try
        {
            var historial = await _obtenerHistorialHandler.EjecutarAsync(
                query,
                cancellationToken);

            return Ok(historial);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensaje = ex.Message
            });
        }
    }

    private Guid? ObtenerUsuarioId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(claim, out var usuarioId)
            ? usuarioId
            : null;
    }
}

public sealed record RegistrarVentaRequest(
    IReadOnlyCollection<RegistrarVentaDetalleRequest> Detalles,
    IReadOnlyCollection<RegistrarVentaDescuentoRequest>? Descuentos = null);

public sealed record RegistrarVentaDetalleRequest(
    Guid PresentacionId,
    int Cantidad);

public sealed record RegistrarVentaDescuentoRequest(
    Guid PresentacionId,
    decimal DescuentoUnitario);