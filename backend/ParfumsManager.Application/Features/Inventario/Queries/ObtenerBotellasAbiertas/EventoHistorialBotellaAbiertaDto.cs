namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerHistorialBotellaAbierta;

public sealed record EventoHistorialBotellaAbiertaDto(
    string TipoEvento,
    DateTimeOffset Fecha,
    Guid? UsuarioId,
    string? Motivo,
    decimal? VolumenAnteriorMl,
    decimal? VolumenResultanteMl,
    decimal? VolumenConsumidoMl,
    int? UnidadesPreparadas,
    decimal? VolumenPorUnidadMl);