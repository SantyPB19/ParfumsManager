using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence.Productos;

public sealed record ProductoCatalogoDto(
    Guid Id,
    string Marca,
    string Nombre,
    TipoPerfume Tipo,
    string Concentracion,
    string? Descripcion,
    string? FamiliaOlfativa,
    bool Activo,
    DateTimeOffset FechaCreacion,
    DateTimeOffset? FechaActualizacion,
    IReadOnlyList<ProductoNotaOlfativaDto> NotasOlfativas,
    IReadOnlyList<ProductoPresentacionDto> Presentaciones
);