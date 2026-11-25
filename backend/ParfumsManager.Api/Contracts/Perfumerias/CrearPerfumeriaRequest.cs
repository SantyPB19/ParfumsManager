using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Perfumerias;

public sealed record CrearPerfumeriaRequest(
    [param: Required]
    [param: StringLength(150, MinimumLength = 2)]
    string NombreComercial,

    [param: Required]
    [param: StringLength(160, MinimumLength = 2)]
    [param: RegularExpression(
        @"^[a-zA-Z0-9]+(?:-[a-zA-Z0-9]+)*$",
        ErrorMessage = "El slug solo puede contener letras, números y guiones, sin espacios al inicio o al final.")]
    string Slug
);