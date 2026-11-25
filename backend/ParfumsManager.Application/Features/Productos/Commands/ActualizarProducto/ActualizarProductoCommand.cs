
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Commands.ActualizarProducto;

public sealed record ActualizarProductoCommand(
    Guid PerfumeriaId,
    Guid ProductoId,
    Guid UsuarioSolicitanteId,
    string Marca,
    string Nombre,
    TipoPerfume Tipo,
    string Concentracion,
    string? Descripcion,
    string? FamiliaOlfativa,
    IReadOnlyList<ActualizarProductoNotaDto> NotasOlfativas,
    IReadOnlyList<ActualizarProductoPresentacionDto> Presentaciones
);

public sealed record ActualizarProductoNotaDto(
    Guid? Id,
    string Nombre,
    EtapaNotaOlfativa Etapa
);

public sealed record ActualizarProductoPresentacionDto(
    Guid? Id,
    TipoPresentacion Tipo,
    decimal VolumenMl,
    decimal PrecioVenta,
    bool Activa
);
