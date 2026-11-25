using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Productos;

public sealed record ActualizarProductoPresentacionRequest(
    Guid? Id,

    [param: Required]
    string Tipo,

    decimal VolumenMl,

    decimal PrecioVenta,

    bool Activa
);