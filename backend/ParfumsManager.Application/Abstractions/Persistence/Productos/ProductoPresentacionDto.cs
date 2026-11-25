using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence.Productos;

public sealed record ProductoPresentacionDto(
    Guid Id,
    TipoPresentacion Tipo,
    decimal VolumenMl,
    decimal PrecioVenta,
    bool Activa
);