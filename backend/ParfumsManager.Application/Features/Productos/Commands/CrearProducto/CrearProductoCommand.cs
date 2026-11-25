
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Commands.CrearProducto;

public sealed record CrearProductoCommand(
    Guid PerfumeriaId,
    Guid UsuarioSolicitanteId,
    string Marca,
    string Nombre,
    TipoPerfume Tipo,
    string Concentracion,
    string? Descripcion,
    string? FamiliaOlfativa,
    IReadOnlyList<CrearProductoNotaDto> NotasOlfativas,
    IReadOnlyList<CrearProductoPresentacionDto> Presentaciones
);
