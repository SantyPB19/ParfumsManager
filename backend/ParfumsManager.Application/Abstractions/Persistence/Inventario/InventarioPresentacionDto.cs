using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence.Inventario;

public sealed record InventarioPresentacionDto(
    Guid InventarioId,
    Guid PresentacionId,
    Guid ProductoId,
    string Marca,
    string Nombre,
    TipoPerfume TipoPerfume,
    TipoPresentacion TipoPresentacion,
    decimal VolumenMl,
    decimal PrecioVenta,
    int UnidadesDisponibles,
    DateTimeOffset FechaCreacion,
    DateTimeOffset? FechaActualizacion
);