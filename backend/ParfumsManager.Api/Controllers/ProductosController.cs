
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Api.Contracts.Productos;
using ParfumsManager.Application.Features.Productos.Commands.ActualizarProducto;
using ParfumsManager.Application.Features.Productos.Commands.CrearProducto;
using ParfumsManager.Application.Features.Productos.Queries.ObtenerCatalogo;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/productos")]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly ObtenerCatalogoHandler _obtenerCatalogoHandler;
    private readonly CrearProductoHandler _crearProductoHandler;
    private readonly ActualizarProductoHandler _actualizarProductoHandler;

    public ProductosController(
        ObtenerCatalogoHandler obtenerCatalogoHandler,
        CrearProductoHandler crearProductoHandler,
        ActualizarProductoHandler actualizarProductoHandler)
    {
        _obtenerCatalogoHandler = obtenerCatalogoHandler;
        _crearProductoHandler = crearProductoHandler;
        _actualizarProductoHandler = actualizarProductoHandler;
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

    private static bool IntentarConvertirEnum<TEnum>(
        string? valor,
        out TEnum resultado)
        where TEnum : struct, Enum
    {
        if (Enum.TryParse<TEnum>(
                valor,
                ignoreCase: true,
                out resultado) &&
            Enum.IsDefined(resultado))
        {
            return true;
        }

        resultado = default;
        return false;
    }

    // GET: api/perfumerias/{perfumeriaId}/productos
    [HttpGet]
    public async Task<IActionResult> ObtenerCatalogo(
        Guid perfumeriaId,
        [FromQuery] string? busqueda,
        [FromQuery] string? tipo,
        [FromQuery] string? familiaOlfativa,
        [FromQuery] bool incluirInactivos = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            TipoPerfume? tipoConvertido = null;

            if (!string.IsNullOrWhiteSpace(tipo))
            {
                if (!IntentarConvertirEnum<TipoPerfume>(
                        tipo,
                        out var tipoEnum))
                {
                    return BadRequest(new
                    {
                        mensaje = "El tipo de perfume no es válido. "
                            + "Valores permitidos: Designer, Arabe, Niche."
                    });
                }

                tipoConvertido = tipoEnum;
            }

            var catalogo =
                await _obtenerCatalogoHandler.HandleAsync(
                    new ObtenerCatalogoQuery(
                        perfumeriaId,
                        usuarioId,
                        busqueda,
                        tipoConvertido,
                        familiaOlfativa,
                        incluirInactivos),
                    cancellationToken);

            return Ok(catalogo);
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

    // POST: api/perfumerias/{perfumeriaId}/productos
    [HttpPost]
    public async Task<IActionResult> CrearProducto(
        Guid perfumeriaId,
        [FromBody] CrearProductoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            if (!IntentarConvertirEnum<TipoPerfume>(
                    request.Tipo,
                    out var tipoPerfume))
            {
                return BadRequest(new
                {
                    mensaje = "El tipo de perfume no es válido. "
                        + "Valores permitidos: Designer, Arabe, Niche."
                });
            }

            if (request.NotasOlfativas is null)
            {
                return BadRequest(new
                {
                    mensaje = "Debes proporcionar la lista de notas olfativas."
                });
            }

            if (request.Presentaciones is null ||
                request.Presentaciones.Count == 0)
            {
                return BadRequest(new
                {
                    mensaje = "Debes proporcionar al menos una presentación."
                });
            }

            var notas = new List<CrearProductoNotaDto>();

            foreach (var nota in request.NotasOlfativas)
            {
                if (nota is null)
                {
                    return BadRequest(new
                    {
                        mensaje = "La lista contiene una nota inválida."
                    });
                }

                if (!IntentarConvertirEnum<EtapaNotaOlfativa>(
                        nota.Etapa,
                        out var etapa))
                {
                    return BadRequest(new
                    {
                        mensaje = $"La etapa '{nota.Etapa}' no es válida. "
                            + "Valores permitidos: Salida, Corazon, Fondo."
                    });
                }

                notas.Add(
                    new CrearProductoNotaDto(
                        nota.Nombre,
                        etapa));
            }

            var presentaciones =
                new List<CrearProductoPresentacionDto>();

            foreach (var presentacion in request.Presentaciones)
            {
                if (presentacion is null)
                {
                    return BadRequest(new
                    {
                        mensaje = "La lista contiene una presentación inválida."
                    });
                }

                if (!IntentarConvertirEnum<TipoPresentacion>(
                        presentacion.Tipo,
                        out var tipoPresentacion))
                {
                    return BadRequest(new
                    {
                        mensaje = $"El tipo de presentación "
                            + $"'{presentacion.Tipo}' no es válido. "
                            + "Valores permitidos: FrascoCompleto, Decant."
                    });
                }

                presentaciones.Add(
                    new CrearProductoPresentacionDto(
                        tipoPresentacion,
                        presentacion.VolumenMl,
                        presentacion.PrecioVenta));
            }

            var command = new CrearProductoCommand(
                perfumeriaId,
                usuarioId,
                request.Marca,
                request.Nombre,
                tipoPerfume,
                request.Concentracion,
                request.Descripcion,
                request.FamiliaOlfativa,
                notas,
                presentaciones);

            var productoId =
                await _crearProductoHandler.HandleAsync(
                    command,
                    cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    id = productoId,
                    perfumeriaId,
                    mensaje = "Producto creado correctamente."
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

    // PUT: api/perfumerias/{perfumeriaId}/productos/{productoId}
    [HttpPut("{productoId:guid}")]
    public async Task<IActionResult> ActualizarProducto(
        Guid perfumeriaId,
        Guid productoId,
        [FromBody] ActualizarProductoRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            if (!IntentarConvertirEnum<TipoPerfume>(
                    request.Tipo,
                    out var tipoPerfume))
            {
                return BadRequest(new
                {
                    mensaje = "El tipo de perfume no es válido. "
                        + "Valores permitidos: Designer, Arabe, Niche."
                });
            }

            if (request.NotasOlfativas is null)
            {
                return BadRequest(new
                {
                    mensaje = "Debes proporcionar la lista de notas olfativas."
                });
            }

            if (request.Presentaciones is null ||
                request.Presentaciones.Count == 0)
            {
                return BadRequest(new
                {
                    mensaje = "Debes proporcionar las presentaciones del producto."
                });
            }

            var notas = new List<ActualizarProductoNotaDto>();

            foreach (var nota in request.NotasOlfativas)
            {
                if (nota is null)
                {
                    return BadRequest(new
                    {
                        mensaje = "La lista contiene una nota inválida."
                    });
                }

                if (!IntentarConvertirEnum<EtapaNotaOlfativa>(
                        nota.Etapa,
                        out var etapa))
                {
                    return BadRequest(new
                    {
                        mensaje = $"La etapa '{nota.Etapa}' no es válida. "
                            + "Valores permitidos: Salida, Corazon, Fondo."
                    });
                }

                notas.Add(
                    new ActualizarProductoNotaDto(
                        nota.Id,
                        nota.Nombre,
                        etapa));
            }

            var presentaciones =
                new List<ActualizarProductoPresentacionDto>();

            foreach (var presentacion in request.Presentaciones)
            {
                if (presentacion is null)
                {
                    return BadRequest(new
                    {
                        mensaje = "La lista contiene una presentación inválida."
                    });
                }

                if (!IntentarConvertirEnum<TipoPresentacion>(
                        presentacion.Tipo,
                        out var tipoPresentacion))
                {
                    return BadRequest(new
                    {
                        mensaje = $"El tipo de presentación "
                            + $"'{presentacion.Tipo}' no es válido. "
                            + "Valores permitidos: FrascoCompleto, Decant."
                    });
                }

                presentaciones.Add(
                    new ActualizarProductoPresentacionDto(
                        presentacion.Id,
                        tipoPresentacion,
                        presentacion.VolumenMl,
                        presentacion.PrecioVenta,
                        presentacion.Activa));
            }

            var command = new ActualizarProductoCommand(
                perfumeriaId,
                productoId,
                usuarioId,
                request.Marca,
                request.Nombre,
                tipoPerfume,
                request.Concentracion,
                request.Descripcion,
                request.FamiliaOlfativa,
                notas,
                presentaciones);

            await _actualizarProductoHandler.HandleAsync(
                command,
                cancellationToken);

            return NoContent();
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
