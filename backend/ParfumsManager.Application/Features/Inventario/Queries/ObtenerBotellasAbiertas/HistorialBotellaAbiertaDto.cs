namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerHistorialBotellaAbierta;

public sealed record HistorialBotellaAbiertaDto(
    Guid BotellaAbiertaId,
    Guid ProductoId,
    string Marca,
    string Nombre,
    decimal VolumenInicialMl,
    decimal VolumenDisponibleMl,
    string Estado,
    DateTimeOffset FechaApertura,
    DateTimeOffset? FechaAgotamiento,
    DateTimeOffset? FechaCierre,
    string? MotivoCierre,
    IReadOnlyList<EventoHistorialBotellaAbiertaDto> Eventos);