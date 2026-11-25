
using System.ComponentModel.DataAnnotations;

namespace ParfumsManager.Api.Contracts.Auth;

public record IniciarSesionRequest(
    [param: Required]
    [param: EmailAddress]
    string Correo,

    [param: Required]
    string Password
);
