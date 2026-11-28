using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;

namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerMovimientos;

public sealed class ObtenerMovimientosHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;

    public ObtenerMovimientosHandler(
        IProductoRepository productos,
        IInventarioRepository inventario)
    {
        _productos = productos;
        _inventario = inventario;
    }

    public async Task<IReadOnlyList<MovimientoInventarioDto>> HandleAsync(
        ObtenerMovimientosQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.PerfumeriaId == Guid.Empty ||
            query.PresentacionId == Guid.Empty ||
            query.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería, presentación y usuario son obligatorios.");
        }

        var puedeConsultar =
            await _productos.UsuarioPuedeConsultarCatalogoAsync(
                query.PerfumeriaId,
                query.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedeConsultar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para consultar el inventario de esta perfumería.");
        }

        var inventario = await _inventario.ObtenerPorPresentacionAsync(
            query.PerfumeriaId,
            query.PresentacionId,
            cancellationToken);

        if (inventario is null)
        {
            throw new KeyNotFoundException(
                "No se encontró inventario para la presentación indicada.");
        }

        return inventario.Movimientos
            .OrderByDescending(m => m.Fecha)
            .Select(m => new MovimientoInventarioDto(
                m.Id,
                m.InventarioProductoId,
                m.Tipo,
                m.Cantidad,
                m.UnidadesAnteriores,
                m.UnidadesResultantes,
                m.Motivo,
                m.UsuarioId,
                m.Fecha))
            .ToList();
    }
}