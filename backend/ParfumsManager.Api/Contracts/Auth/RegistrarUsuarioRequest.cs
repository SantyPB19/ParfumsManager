using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Auth;

public sealed record RegistrarUsuarioRequest(
    [param: Required]
    [param: StringLength(160, MinimumLength = 2)]
    string NombreCompleto,

    [param: Required]
    [param: EmailAddress]
    string Correo,

    [param: Required]
    [param: MinLength(8)]
    string Password
);