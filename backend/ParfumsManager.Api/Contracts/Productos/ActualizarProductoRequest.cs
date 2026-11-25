using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Productos;

public sealed record ActualizarProductoRequest(
    [param: Required]
    [param: StringLength(120, MinimumLength = 1)]
    string Marca,

    [param: Required]
    [param: StringLength(180, MinimumLength = 1)]
    string Nombre,

    [param: Required]
    string Tipo,

    [param: Required]
    [param: StringLength(60, MinimumLength = 1)]
    string Concentracion,

    [param: StringLength(1500)]
    string? Descripcion,

    [param: StringLength(100)]
    string? FamiliaOlfativa,

    [param: Required]
    IReadOnlyList<ActualizarProductoNotaRequest>? NotasOlfativas,

    [param: Required]
    IReadOnlyList<ActualizarProductoPresentacionRequest>? Presentaciones
);