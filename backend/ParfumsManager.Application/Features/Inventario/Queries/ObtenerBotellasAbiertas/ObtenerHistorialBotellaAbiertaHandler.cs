using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerHistorialBotellaAbierta;

public sealed class ObtenerHistorialBotellaAbiertaHandler
{
    private readonly IProductoRepository _productos;
    private readonly IBotellaAbiertaRepository _botellasAbiertas;

    public ObtenerHistorialBotellaAbiertaHandler(
        IProductoRepository productos,
        IBotellaAbiertaRepository botellasAbiertas)
    {
        _productos = productos;
        _botellasAbiertas = botellasAbiertas;
    }

    public async Task<HistorialBotellaAbiertaDto> HandleAsync(
        ObtenerHistorialBotellaAbiertaQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.PerfumeriaId == Guid.Empty ||
            query.BotellaAbiertaId == Guid.Empty ||
            query.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería, botella y usuario son obligatorios.");
        }

        var puedeConsultar =
            await _productos.UsuarioPuedeConsultarCatalogoAsync(
                query.PerfumeriaId,
                query.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedeConsultar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para consultar el historial de esta botella.");
        }

        var botella =
            await _botellasAbiertas.ObtenerPorIdConHistorialAsync(
                query.PerfumeriaId,
                query.BotellaAbiertaId,
                cancellationToken);

        if (botella is null)
        {
            throw new KeyNotFoundException(
                "No se encontró la botella abierta en esta perfumería.");
        }

        var eventos = new List<EventoHistorialBotellaAbiertaDto>();

        // Evento de apertura.
        eventos.Add(new EventoHistorialBotellaAbiertaDto(
            TipoEvento: "Apertura",
            Fecha: botella.FechaApertura,
            UsuarioId: botella.UsuarioAperturaId,
            Motivo: "Apertura de botella madre.",
            VolumenAnteriorMl: null,
            VolumenResultanteMl: botella.VolumenInicialMl,
            VolumenConsumidoMl: null,
            UnidadesPreparadas: null,
            VolumenPorUnidadMl: null));

        // Eventos de preparación de decants.
        foreach (var preparacion in botella.Preparaciones)
        {
            eventos.Add(new EventoHistorialBotellaAbiertaDto(
                TipoEvento: "Preparación de decants",
                Fecha: preparacion.Fecha,
                UsuarioId: preparacion.UsuarioId,
                Motivo: null,
                VolumenAnteriorMl: null,
                VolumenResultanteMl: null,
                VolumenConsumidoMl: preparacion.VolumenTotalConsumidoMl,
                UnidadesPreparadas: preparacion.UnidadesPreparadas,
                VolumenPorUnidadMl: preparacion.VolumenPorUnidadMl));
        }

        // Eventos de ajuste de volumen.
        foreach (var ajuste in botella.Ajustes)
        {
            eventos.Add(new EventoHistorialBotellaAbiertaDto(
                TipoEvento: "Ajuste de volumen",
                Fecha: ajuste.Fecha,
                UsuarioId: ajuste.UsuarioId,
                Motivo: ajuste.Motivo,
                VolumenAnteriorMl: ajuste.VolumenAnteriorMl,
                VolumenResultanteMl: ajuste.VolumenResultanteMl,
                VolumenConsumidoMl: null,
                UnidadesPreparadas: null,
                VolumenPorUnidadMl: null));
        }

        // Evento de cierre, cuando exista.
        if (botella.FechaCierre.HasValue)
        {
            eventos.Add(new EventoHistorialBotellaAbiertaDto(
                TipoEvento: "Cierre",
                Fecha: botella.FechaCierre.Value,
                UsuarioId: null,
                Motivo: botella.MotivoCierre,
                VolumenAnteriorMl: null,
                VolumenResultanteMl: botella.VolumenDisponibleMl,
                VolumenConsumidoMl: null,
                UnidadesPreparadas: null,
                VolumenPorUnidadMl: null));
        }

        var eventosOrdenados = eventos
            .OrderByDescending(e => e.Fecha)
            .ToList();

        return new HistorialBotellaAbiertaDto(
            BotellaAbiertaId: botella.Id,
            ProductoId: botella.ProductoId,
            Marca: botella.PresentacionOrigen.Producto.Marca,
            Nombre: botella.PresentacionOrigen.Producto.Nombre,
            VolumenInicialMl: botella.VolumenInicialMl,
            VolumenDisponibleMl: botella.VolumenDisponibleMl,
            Estado: botella.Estado.ToString(),
            FechaApertura: botella.FechaApertura,
            FechaAgotamiento: botella.FechaAgotamiento,
            FechaCierre: botella.FechaCierre,
            MotivoCierre: botella.MotivoCierre,
            Eventos: eventosOrdenados);
    }
}