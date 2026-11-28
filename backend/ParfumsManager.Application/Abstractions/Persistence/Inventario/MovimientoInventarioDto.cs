using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence.Inventario;

public sealed record MovimientoInventarioDto(
    Guid Id,
    Guid InventarioProductoId,
    TipoMovimientoInventario Tipo,
    int Cantidad,
    int UnidadesAnteriores,
    int UnidadesResultantes,
    string Motivo,
    Guid UsuarioId,
    DateTimeOffset Fecha
);