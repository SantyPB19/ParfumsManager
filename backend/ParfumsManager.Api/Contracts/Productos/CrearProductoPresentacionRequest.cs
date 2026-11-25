
using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Productos;

public sealed record CrearProductoPresentacionRequest(
    [param: Required]
    string Tipo,

    decimal VolumenMl,

    decimal PrecioVenta
);
