
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerBotellasAbiertas;

public sealed record BotellaAbiertaDto(
    Guid Id,
    Guid ProductoId,
    string Marca,
    string Nombre,
    TipoPerfume TipoPerfume,
    Guid PresentacionOrigenId,
    decimal VolumenInicialMl,
    decimal VolumenDisponibleMl,
    EstadoBotellaAbierta Estado,
    DateTimeOffset FechaApertura,
    DateTimeOffset? FechaAgotamiento,
    string? MotivoCierre,
    DateTimeOffset? FechaCierre
);
