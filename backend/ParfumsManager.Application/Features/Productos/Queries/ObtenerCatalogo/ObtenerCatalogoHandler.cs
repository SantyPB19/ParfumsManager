
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Productos;

namespace ParfumsManager.Application.Features.Productos.Queries.ObtenerCatalogo;

public sealed class ObtenerCatalogoHandler
{
    private readonly IProductoRepository _productos;

    public ObtenerCatalogoHandler(
        IProductoRepository productos)
    {
        _productos = productos;
    }

    public async Task<IReadOnlyList<ProductoCatalogoDto>> HandleAsync(
        ObtenerCatalogoQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.PerfumeriaId == Guid.Empty ||
            query.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería y usuario son obligatorios.");
        }

        if (query.Tipo.HasValue &&
            !Enum.IsDefined(query.Tipo.Value))
        {
            throw new ArgumentException(
                "El tipo de perfume no es válido.");
        }

        var puedeConsultar =
            await _productos.UsuarioPuedeConsultarCatalogoAsync(
                query.PerfumeriaId,
                query.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedeConsultar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para consultar el catálogo de esta perfumería.");
        }

        if (query.IncluirInactivos)
        {
            var puedeGestionar =
                await _productos.UsuarioPuedeGestionarCatalogoAsync(
                    query.PerfumeriaId,
                    query.UsuarioSolicitanteId,
                    cancellationToken);

            if (!puedeGestionar)
            {
                throw new UnauthorizedAccessException(
                    "No tienes permisos para consultar productos inactivos.");
            }
        }

        return await _productos.ObtenerCatalogoAsync(
            perfumeriaId: query.PerfumeriaId,
            busqueda: query.Busqueda,
            tipo: query.Tipo,
            familiaOlfativa: query.FamiliaOlfativa,
            incluirInactivos: query.IncluirInactivos,
            cancellationToken: cancellationToken);
    }
}
