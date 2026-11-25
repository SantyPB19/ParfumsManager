
namespace ParfumsManager.Application.Features.Auth.Commands.IniciarSesion;

public sealed record IniciarSesionCommand(
    string Correo,
    string Password);
