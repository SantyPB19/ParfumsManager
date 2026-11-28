using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;

namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerInventario;

public sealed class ObtenerInventarioHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;

    public ObtenerInventarioHandler(
        IProductoRepository productos,
        IInventarioRepository inventario)
    {
        _productos = productos;
        _inventario = inventario;
    }

    public async Task<IReadOnlyList<InventarioPresentacionDto>> HandleAsync(
        ObtenerInventarioQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.PerfumeriaId == Guid.Empty ||
            query.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería y usuario son obligatorios.");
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

        return await _inventario.ObtenerInventarioAsync(
            query.PerfumeriaId,
            cancellationToken);
    }
}