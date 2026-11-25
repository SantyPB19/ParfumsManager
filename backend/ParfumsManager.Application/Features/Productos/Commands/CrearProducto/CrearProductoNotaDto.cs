
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Commands.CrearProducto;

public sealed record CrearProductoNotaDto(
    string Nombre,
    EtapaNotaOlfativa Etapa
);
