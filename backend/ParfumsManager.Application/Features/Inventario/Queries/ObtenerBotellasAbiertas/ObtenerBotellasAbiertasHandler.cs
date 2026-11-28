
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;

namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerBotellasAbiertas;

public sealed class ObtenerBotellasAbiertasHandler
{
    private readonly IProductoRepository _productos;
    private readonly IBotellaAbiertaRepository _botellasAbiertas;

    public ObtenerBotellasAbiertasHandler(
        IProductoRepository productos,
        IBotellaAbiertaRepository botellasAbiertas)
    {
        _productos = productos;
        _botellasAbiertas = botellasAbiertas;
    }

    public async Task<IReadOnlyList<BotellaAbiertaDto>> HandleAsync(
        ObtenerBotellasAbiertasQuery query,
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
                "No tienes permisos para consultar las botellas abiertas de esta perfumería.");
        }

        var botellas =
            await _botellasAbiertas.ObtenerPorPerfumeriaAsync(
                query.PerfumeriaId,
                cancellationToken);

        return botellas
            .Select(b => new BotellaAbiertaDto(
                b.Id,
                b.ProductoId,
                b.PresentacionOrigen.Producto.Marca,
                b.PresentacionOrigen.Producto.Nombre,
                b.PresentacionOrigen.Producto.Tipo,
                b.PresentacionOrigenId,
                b.VolumenInicialMl,
                b.VolumenDisponibleMl,
                b.Estado,
                b.FechaApertura,
                b.FechaAgotamiento,
                b.MotivoCierre,
                b.FechaCierre))
            .ToList();
    }
}
