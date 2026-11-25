
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Commands.CrearProducto;

public sealed record CrearProductoPresentacionDto(
    TipoPresentacion Tipo,
    decimal VolumenMl,
    decimal PrecioVenta
);
