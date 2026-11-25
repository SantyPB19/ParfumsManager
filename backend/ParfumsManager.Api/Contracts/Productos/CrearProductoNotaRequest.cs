using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Productos;

public sealed record CrearProductoNotaRequest(
    [param: Required]
    [param: StringLength(100, MinimumLength = 1)]
    string Nombre,

    [param: Required]
    string Etapa
);